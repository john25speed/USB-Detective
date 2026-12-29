using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Linq;
using System.Text.RegularExpressions;
namespace Soschen {
class Device {
 public string Id,Name,Port,Parent,Model,Service;
 public int Problem;
 public bool Hub {get{return Service.StartsWith("USBHUB",StringComparison.OrdinalIgnoreCase);}}
 public string Label {get{return Name+"  ·  "+Port;}}
}
static class Usb {
 const string dll="cfgmgr32.dll";
 [DllImport(dll,CharSet=CharSet.Unicode)]static extern int CM_Get_Device_ID_List_SizeW(out int len,string filter,int flags);
 [DllImport(dll,CharSet=CharSet.Unicode)]static extern int CM_Get_Device_ID_ListW(string filter,[Out]char[] ids,int len,int flags);
 [DllImport(dll,CharSet=CharSet.Unicode)]static extern int CM_Locate_DevNodeW(out int node,string id,int flags);
 [DllImport(dll,CharSet=CharSet.Unicode)]static extern int CM_Get_DevNode_Registry_PropertyW(int node,int prop,out int type,byte[] buf,ref int size,int flags);
 [DllImport(dll)]static extern int CM_Get_Parent(out int parent,int node,int flags);
 [DllImport(dll)]static extern int CM_Get_DevNode_Status(out int status,out int problem,int node,int flags);
 [DllImport(dll,CharSet=CharSet.Unicode)]static extern int CM_Get_Device_IDW(int node,StringBuilder id,int size,int flags);
 [StructLayout(LayoutKind.Sequential)]struct Key{public Guid fmtid;public uint pid;}
 [DllImport(dll)]static extern int CM_Get_DevNode_PropertyW(int node,ref Key key,out int type,byte[] buf,ref int size,int flags);
 static string Get(int node,int prop){
  int type,n=2048;byte[] buf=new byte[n];
  var k=new Key{fmtid=new Guid("540b947e-8b40-45bc-a8a2-6a0b894cbda2"),pid=4};
  int code=prop==0?CM_Get_DevNode_PropertyW(node,ref k,out type,buf,ref n,0):CM_Get_DevNode_Registry_PropertyW(node,prop,out type,buf,ref n,0);
  return code==0?Encoding.Unicode.GetString(buf,0,n).TrimEnd('\0').Trim():"";
 }
 static string Parent(int node){
  int pn;var id=new StringBuilder(512);
  return CM_Get_Parent(out pn,node,0)==0&&CM_Get_Device_IDW(pn,id,id.Capacity,0)==0?id.ToString().ToUpperInvariant():"";
 }
 public static string Pretty(string loc){
  var m=Regex.Match(loc,@"Port_#(\d+)\.Hub_#(\d+)",RegexOptions.IgnoreCase);
  return m.Success?"Хаб "+int.Parse(m.Groups[2].Value)+" / порт "+int.Parse(m.Groups[1].Value):"Порт не указан";
 }
 public static Dictionary<string,Device> Scan(){
  const int filter=0x101; int n;
  if(CM_Get_Device_ID_List_SizeW(out n,"USB",filter)!=0)throw new Exception("Список USB недоступен");
  char[] buf=new char[n+512];
  if(CM_Get_Device_ID_ListW("USB",buf,buf.Length,filter)!=0)throw new Exception("Состав USB меняется");
  var result=new Dictionary<string,Device>();
  var functions=new List<Device>();
  foreach(string id in new string(buf).ToUpperInvariant().Split(new[]{'\0'},StringSplitOptions.RemoveEmptyEntries)){
   if(!id.StartsWith(@"USB\")||id.StartsWith(@"USB\ROOT_HUB"))continue;
   int node,status,problem;
   if(CM_Locate_DevNodeW(out node,id,0)!=0)continue;
   string model=id.Split('\\')[1],bus=Get(node,0),friendly=Get(node,13),desc=Get(node,1);
   string name=new[]{friendly,bus,desc,model}.First(x=>x.Length>0);
   CM_Get_DevNode_Status(out status,out problem,node,0);
   var d=new Device{Id=id,Model=model,Name=name,Port=Pretty(Get(node,14)),Parent=Parent(node),Problem=problem,Service=Get(node,5)};
   if(model.Contains("&MI_"))functions.Add(d);else result[id]=d;
  }
  foreach(var d in result.Values){
   var children=functions.Where(x=>x.Parent==d.Id).ToArray();
   if(children.Any(x=>x.Service.Equals("BTHUSB",StringComparison.OrdinalIgnoreCase))){
    var bt=children.First(x=>x.Service.Equals("BTHUSB",StringComparison.OrdinalIgnoreCase));
    d.Name=bt.Name+(children.Any(x=>x.Name.Contains("LAN")||x.Name.Contains("Wi-Fi"))?" + Wi-Fi":"");
   }
  }
  return result;
 }
 public static string InterfaceId(string raw){
  string[] parts=raw.ToUpperInvariant().Split('#');
  if(parts.Length<4||!parts[0].EndsWith("USB"))return "";
  return @"USB\"+parts[1]+"\\"+parts[2];
 }
}
}
