using System;
using System.IO;
using System.Text;
using YamlDotNet.RepresentationModel;

static partial class Voidburn {
    internal static string RecordingFolder { get { return Path.Combine(ConfigDir,"binary","Voidburn"); } }
    static string RecordingPreference(string profile) { return Path.Combine(profile,"voidburn-recording.txt"); }
    internal static bool RecordingEnabled(string profile) {
        string path=RecordingPreference(profile);
        return File.Exists(path) && String.Equals(File.ReadAllText(path).Trim(),"true",StringComparison.OrdinalIgnoreCase);
    }
    internal static void SetRecordingEnabled(string profile,bool enabled) {
        Directory.CreateDirectory(profile);
        string path=RecordingPreference(profile),temporary=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try {
            File.WriteAllText(temporary,enabled?"true\n":"false\n",new UTF8Encoding(false));
            if(File.Exists(path))File.Replace(temporary,path,null);else File.Move(temporary,path);
        } finally { if(File.Exists(temporary))File.Delete(temporary); }
    }
    internal static string WithRecordingPreference(string incoming,bool enabled) {
        ValidateTarget(incoming);
        var yaml=Parse(incoming);
        var target=(YamlMappingNode)Entries(yaml).Children[0];
        target.Children[new YamlScalarNode("export_binaries")]=new YamlScalarNode(enabled?"true":"false");
        target.Children[new YamlScalarNode("binary_folder")]=new YamlScalarNode("Voidburn");
        using(var writer=new StringWriter()){yaml.Save(writer,false);return writer.ToString();}
    }
    static void RecordingSelfTest(string report) {
        string root=Path.Combine(Path.GetDirectoryName(report),"recording-tests-"+Guid.NewGuid().ToString("N"));
        string profile=Path.Combine(root,"profile"),config=Path.Combine(profile,".rsprox");
        string incoming=Encoding.UTF8.GetString(Resource("proxy-targets.yaml"));
        Func<string,string> flag=text=>Value((YamlMappingNode)Entries(Parse(text)).Children[0],"export_binaries");
        Assert(!RecordingEnabled(profile),"New players must default off.");
        Assert(flag(WithRecordingPreference(incoming,false))=="false","Default did not enforce recording off.");
        SetRecordingEnabled(profile,true);Assert(RecordingEnabled(profile),"Opt-in was not saved.");
        string target=UpdateTarget(config,incoming);Assert(flag(File.ReadAllText(target))=="true","Downloaded default overwrote opt-in.");
        string saved=File.ReadAllText(target);int backups=Directory.GetFiles(config,"*.revenant-backup-*").Length;
        UpdateTarget(config,incoming);Assert(flag(File.ReadAllText(target))=="true","A later startup lost opt-in.");
        Assert(File.ReadAllText(target)==saved && Directory.GetFiles(config,"*.revenant-backup-*").Length==backups,"An unchanged startup rewrote target settings.");
        Assert(!RecordingEnabled(Path.Combine(root,"another-player")),"Recording leaked to another profile.");
        string foreign="config:\n- name: Another world\n  export_binaries: true\n";
        var merged=Entries(Parse(MergeTargets(foreign,WithRecordingPreference(incoming,false))));
        Assert(Value((YamlMappingNode)merged.Children[0],"export_binaries")=="true","Another target's setting changed.");
        SetRecordingEnabled(profile,false);UpdateTarget(config,incoming);Assert(flag(File.ReadAllText(target))=="false","Opt-out did not survive startup.");
        string serverEnabled=WithRecordingPreference(incoming,true);Assert(flag(serverEnabled)=="true","Server opt-in fixture was not enabled.");
        Assert(flag(WithRecordingPreference(serverEnabled,false))=="false","Server default must not opt players in.");
        File.WriteAllText(report,"PASS: default off; explicit persistent opt-in; repeated target refresh; profile isolation; other target preservation; opt-out; server cannot opt players in; unchanged refresh does not rewrite files.\r\n");
    }
}
