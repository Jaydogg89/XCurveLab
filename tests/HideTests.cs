using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Linq;

static class Lang {public static bool ru=false;}
class HideTests : IHideDriver {
    static string root;
    static string[] pad={@"USB\VID_FAKE",@"HID\VID_FAKE"};
    static bool inverse,fail;
    string PathFor(int i){return Path.Combine(root,"list"+i);}
    public bool Active {
        get{return File.Exists(PathFor(4));}
        set{if(value)File.WriteAllText(PathFor(4),"1");else File.Delete(PathFor(4));}
    }
    public bool Inverse {get{return inverse;}}
    public string[] List(int i){return File.Exists(PathFor(i))?File.ReadAllLines(PathFor(i)):new string[0];}
    public void Set(int i,string[] a){
        File.WriteAllLines(PathFor(i),a);
        if(fail && i==2){fail=false;throw new IOException();}
    }
    public void Dispose(){}
    static void Check(bool ok,string name){
        if(!ok)throw new Exception(name);
        Console.WriteLine("PASS "+name);
    }
    static int Main(string[] args){
        root=Environment.GetEnvironmentVariable("XCURVE_TEST_DIR");
        if(args.Length==0){
            root=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
            Environment.SetEnvironmentVariable("XCURVE_TEST_DIR",root);
        }
        string journal=Path.Combine(root,"pending");
        var d=new HideTests();
        var session=new HideSession(journal,()=>d);
        if(args.Length==4)return HideGuard.Watch(args,session);
        if(args.Length==1){
            using(var guard=new HideGuard(pad)){
                File.WriteAllText(Path.Combine(root,"ready"),"1");
                Thread.Sleep(15000);
            }
            return 0;
        }
        Console.WriteLine("Present physical interfaces: "+string.Join(", ",GameDevices.Physical()));
        Console.WriteLine(HideDriver.Image());
        d.Set(0,new[]{"other"});
        using(var g=new HideGuard(pad)){
            Check(d.Active && d.List(2).SequenceEqual(pad) && d.List(0).Contains(HideDriver.Image()),"apply");
        }
        Check(!d.Active && d.List(0).SequenceEqual(new[]{"other"}) && !d.List(2).Any(),"normal restore");
        fail=true;
        try{session.Run("app",pad,()=>{});throw new Exception("expected failure");}catch(IOException){}
        Check(!d.Active && !d.List(2).Any() && d.List(0).Length==1,"partial write rollback");
        inverse=true;
        try{session.Run("app",pad,()=>{});throw new Exception("inverse");}catch(IOException){}
        inverse=false;
        Check(!d.Active && !File.Exists(journal),"inverse rejected");
        d.Set(2,new[]{"otherPad"});
        try{session.Run("app",pad,()=>{});throw new Exception("conflict");}catch(IOException){}
        Check(!d.Active && d.List(2).Single()=="otherPad","unrelated devices protected");
        d.Active=true;
        session.Run("other",pad,()=>d.Set(2,d.List(2).Concat(new[]{"new"}).ToArray()));
        Check(d.Active && d.List(2).SequenceEqual(new[]{"otherPad","new"}) && d.List(0).Single()=="other","preserve changes");
        File.WriteAllLines(journal,new[]{"0","","new"});
        session.Recover();session.Recover();
        Check(!d.Active && !File.Exists(journal) && d.List(2).Single()=="otherPad","restart / idempotence");
        d.Set(2,new string[0]);
        using(var p=Process.Start(new ProcessStartInfo(Process.GetCurrentProcess().MainModule.FileName,"parent"){UseShellExecute=false,CreateNoWindow=true})){
            for(int i=0;i<100 && !File.Exists(Path.Combine(root,"ready"));i++)Thread.Sleep(50);
            Check(d.Active && File.Exists(journal),"parent running");
            p.Kill();p.WaitForExit();
            for(int i=0;i<100 && File.Exists(journal);i++)Thread.Sleep(50);
            Check(!File.Exists(journal) && !d.Active && !d.List(2).Any() && d.List(0).Single()=="other","forced parent termination");
        }
        foreach(string file in Directory.GetFiles(root))File.Delete(file);
        Directory.Delete(root);
        return 0;
    }
}
