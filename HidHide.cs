using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Threading;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

interface IHideDriver : IDisposable {
    string[] List(int index);
    void Set(int index,string[] list);
    bool Active {get;set;}
    bool Inverse {get;}
}

sealed class HideDriver : IHideDriver {
    [DllImport("kernel32",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern SafeFileHandle CreateFile(string path,uint access,int share,IntPtr security,int mode,int flags,IntPtr template);
    [DllImport("kernel32",SetLastError=true)]
    static extern bool DeviceIoControl(SafeFileHandle h,uint code,byte[] input,int size,[Out] byte[] output,int capacity,out int used,IntPtr overlap);
    [DllImport("kernel32",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern int GetFinalPathNameByHandle(SafeFileHandle file,StringBuilder target,int size,int flags);
    readonly SafeFileHandle handle=CreateFile(@"\\.\HidHide",0x80000000,7,IntPtr.Zero,3,0,IntPtr.Zero);
    public HideDriver(){if(handle.IsInvalid)throw new Win32Exception(Marshal.GetLastWin32Error());}
    public void Dispose(){handle.Dispose();}
    public static string Image(){
        string path=Process.GetCurrentProcess().MainModule.FileName;
        var target=new StringBuilder(32768);
        using(var file=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)){
            int n=GetFinalPathNameByHandle(file.SafeFileHandle,target,target.Capacity,2);
            if(n==0 || n>=target.Capacity)throw new Win32Exception(Marshal.GetLastWin32Error());
        }
        return target.ToString();
    }
    // HidHideIoctlContract.h, functions 2048..2055, METHOD_BUFFERED, FILE_READ_DATA
    int Call(int index,byte[] input,byte[] output){
        int used;
        if(!DeviceIoControl(handle,0x80016000u+4u*(uint)index,input,input==null?0:input.Length,
            output,output==null?0:output.Length,out used,IntPtr.Zero))
            throw new Win32Exception(Marshal.GetLastWin32Error());
        return used;
    }
    bool Flag(int index){
        byte[] b=new byte[1];
        if(Call(index,null,b)!=1)throw new InvalidDataException();
        return b[0]!=0;
    }
    public bool Active {get{return Flag(4);}set{Call(5,new[]{(byte)(value?1:0)},null);}}
    public bool Inverse {get{return Flag(6);}}
    public string[] List(int index){
        int size=Call(index,null,null);
        if(size==0)return new string[0];
        var b=new byte[size];
        int n=Call(index,null,b);
        if(n<0 || n>b.Length || n%2!=0)throw new InvalidDataException();
        return Encoding.Unicode.GetString(b,0,n).Split(new[]{'\0'},StringSplitOptions.RemoveEmptyEntries);
    }
    public void Set(int index,string[] list){
        Call(index+1,Encoding.Unicode.GetBytes(string.Join("\0",list)+"\0\0"),null);
    }
}

static class GameDevices {
    [StructLayout(LayoutKind.Sequential)]
    struct PropertyKey {public Guid format;public uint id;}
    [DllImport("cfgmgr32",CharSet=CharSet.Unicode)]
    static extern int CM_Get_DevNode_PropertyW(uint node,ref PropertyKey key,out uint type,[Out] byte[] data,ref int length,int flags);
    public static bool HasFilter(string id){
        uint node,type;
        var key=new PropertyKey{format=new Guid("540b947e-8b40-45bc-a8a2-6a0b894cbda2"),id=14}; // DEVPKEY_Device_Stack
        var data=new byte[8192];
        int size=data.Length;
        return CM_Locate_DevNodeW(out node,id,0)==0 &&
            CM_Get_DevNode_PropertyW(node,ref key,out type,data,ref size,0)==0 &&
            Encoding.Unicode.GetString(data,0,size).Split('\0').Contains(@"\Driver\HidHide",StringComparer.OrdinalIgnoreCase);
    }
    [DllImport("cfgmgr32",CharSet=CharSet.Unicode)]
    static extern int CM_Get_Device_Interface_ListW(ref Guid guid,string id,[Out] char[] data,int length,int flags);
    [DllImport("cfgmgr32",CharSet=CharSet.Unicode)]
    static extern int CM_Locate_DevNodeW(out uint node,string id,int flags);
    [DllImport("cfgmgr32")] static extern int CM_Get_Parent(out uint parent,uint child,int flags);
    [DllImport("cfgmgr32",CharSet=CharSet.Unicode)]
    static extern int CM_Get_Device_IDW(uint node,StringBuilder id,int length,int flags);
    static string[] Devices(string name){
        Guid guid=new Guid(name);
        var data=new char[131072];
        if(CM_Get_Device_Interface_ListW(ref guid,null,data,data.Length,0)!=0)throw new IOException("PnP");
        return new string(data).Split(new[]{'\0'},StringSplitOptions.RemoveEmptyEntries)
            .Where(p=>p.StartsWith(@"\\?\") && p.Contains("#{"))
            .Select(p=>p.Substring(4,p.IndexOf("#{",StringComparison.Ordinal)-4).Replace('#','\\').ToUpperInvariant())
            .Distinct().ToArray();
    }
    static string Parent(string id){
        uint node,parent;
        var text=new StringBuilder(512);
        if(CM_Locate_DevNodeW(out node,id,0)!=0 || CM_Get_Parent(out parent,node,0)!=0 ||
           CM_Get_Device_IDW(parent,text,text.Capacity,0)!=0)return "";
        return text.ToString().ToUpperInvariant();
    }
    // Run before ViGEm creates another XUSB interface. Never choose by VID/PID alone.
    public static string[] Physical(){
        var usb=Devices("ec87f1e3-c13b-4100-b5f7-8b84d54260cb");
        if(usb.Length!=1 || !usb[0].StartsWith(@"USB\VID_"))return new string[0];
        string parent=Parent(usb[0]);
        if(!parent.StartsWith(@"USB\ROOT_HUB") && !parent.StartsWith(@"USB\VID_"))return new string[0];
        var hid=Devices("4d1e55b2-f16f-11cf-88cb-001111000030")
            .Where(x=>x.StartsWith(@"HID\VID_") && x.Contains("&IG_") && Parent(Parent(x))==usb[0]);
        return usb.Concat(hid).ToArray();
    }
}

sealed class HideSession {
    readonly string journal;
    readonly Func<IHideDriver> open;
    static readonly StringComparer Eq=StringComparer.OrdinalIgnoreCase;
    public HideSession(string path,Func<IHideDriver> factory){journal=path;open=factory;}
    public static HideSession Local(){
        return new HideSession(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "XCurveLab","hide.pending"),()=>new HideDriver());
    }
    static void Update(IHideDriver d,int index,string[] items,bool add){
        if(items.Length==0)return;
        var old=d.List(index);
        var next=(add?old.Union(items,Eq):old.Except(items,Eq)).ToArray();
        if(!old.SequenceEqual(next,Eq))d.Set(index,next);
        var check=d.List(index);
        if(items.Any(x=>check.Contains(x,Eq)!=add))throw new IOException("HidHide: verification failed");
    }
    void Apply(string image,string[] ids){
        using(var d=open()){
            var hidden=d.List(2);
            bool active=d.Active;
            if(d.Inverse || (!active && hidden.Except(ids,Eq).Any()))
                throw new IOException("HidHide: conflicting configuration");
            string app=d.List(0).Contains(image,Eq)?"":image;
            var added=ids.Except(hidden,Eq).ToArray();
            var lines=new[]{active?"1":"0",app}.Concat(added).ToArray();
            Directory.CreateDirectory(Path.GetDirectoryName(journal));
            using(var f=new FileStream(journal+".tmp",FileMode.Create,FileAccess.Write,FileShare.None)){
                byte[] data=Encoding.UTF8.GetBytes(string.Join("\n",lines)+"\n");
                f.Write(data,0,data.Length);f.Flush(true);
            }
            File.Move(journal+".tmp",journal);
            if(app!="")Update(d,0,new[]{app},true);
            Update(d,2,added,true);
            if(!active)d.Active=true;
            if(!d.Active)throw new IOException("HidHide: inactive");
        }
    }
    void Restore(){
        if(!File.Exists(journal))return;
        var lines=File.ReadAllLines(journal);
        if(lines.Length<2 || (lines[0]!="0" && lines[0]!="1"))throw new InvalidDataException();
        using(var d=open()){
            if(lines[0]=="0" && d.Active){
                d.Active=false;
                if(d.Active)throw new IOException("HidHide: still active");
            }
            Update(d,2,lines.Skip(2).ToArray(),false);
            if(lines[1]!="")Update(d,0,new[]{lines[1]},false);
        }
        File.Delete(journal);
    }
    public void Run(string image,string[] ids,Action wait){
        using(var mutex=new Mutex(false,@"Global\XCurveLab.HidHide.092")){
            try{if(!mutex.WaitOne(0))throw new IOException("HidHide: busy");}
            catch(AbandonedMutexException){}
            try{
                Restore();
                if(wait==null)return;
                try{Apply(image,ids);wait();}
                finally{
                    for(int i=0;;i++){
                        try{Restore();break;}
                        catch{if(i==9)throw;Thread.Sleep(150);}
                    }
                }
            }finally{mutex.ReleaseMutex();}
        }
    }
    public void Recover(){if(File.Exists(journal))Run(null,null,null);}
}

// A second instance owns the driver changes. The parent's process handle also
// signals when Windows terminates it without running FormClosing or finally.
sealed class HideGuard : IDisposable {
    readonly EventWaitHandle stop;
    readonly Process child;
    public HideGuard(string[] ids){
        string key="XCurveLab-"+Guid.NewGuid().ToString("N");
        stop=new EventWaitHandle(false,EventResetMode.ManualReset,key);
        using(var ready=new EventWaitHandle(false,EventResetMode.ManualReset,key+"-ready")){
            try{
                child=Process.Start(new ProcessStartInfo(Process.GetCurrentProcess().MainModule.FileName,
                    "--hide-guard "+Process.GetCurrentProcess().Id+" "+key+" "+
                    Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Join("\n",ids)))){UseShellExecute=false,CreateNoWindow=true});
                for(int i=0;i<100;i++){
                    if(ready.WaitOne(50))return;
                    if(child.HasExited)break;
                }
                throw new IOException(Lang.ru?"HidHide не запущен. Проверьте настройки драйвера.":"HidHide failed. Check driver settings.");
            }catch{Dispose();throw;}
        }
    }
    public bool Failed {get{return child.HasExited;}}
    public void Dispose(){
        stop.Set();stop.Dispose();
        if(child==null)return;
        using(child)if(!child.WaitForExit(5000) || child.ExitCode==2)
            throw new IOException(Lang.ru?"HidHide: проверьте видимость геймпада. Нажмите «Вернуть доступ».":"HidHide: check visibility and click Restore.");
    }
    public static int Watch(string[] args,HideSession session){
        try{
            using(var parent=Process.GetProcessById(int.Parse(args[1])))
            using(var stop=EventWaitHandle.OpenExisting(args[2]))
            using(var ready=EventWaitHandle.OpenExisting(args[2]+"-ready")){
                if(parent.MainModule.FileName!=Process.GetCurrentProcess().MainModule.FileName)return 1;
                var ids=Encoding.UTF8.GetString(Convert.FromBase64String(args[3])).Split('\n');
                if(ids.Length==0 || ids.Any(x=>!x.StartsWith(@"USB\VID_") && !x.StartsWith(@"HID\VID_")))return 1;
                if(stop.WaitOne(0) || parent.HasExited)return 1;
                session.Run(HideDriver.Image(),ids,delegate{
                    ready.Set();
                    while(!stop.WaitOne(100) && !parent.HasExited){}
                });
            }
            return 0;
        }catch{
            try{session.Recover();return 1;}catch{return 2;}
        }
    }
}
