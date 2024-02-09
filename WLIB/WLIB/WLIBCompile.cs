/*
[*==========================================================================================================*]
[|								WLIB modification for People Playground										|]
[|								   By Woowz11	License: BY-NC-ND 4.0										|]
[*==========================================================================================================*]
*/

#region Using
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Newtonsoft.Json;
using JetBrains.Annotations;
using WLIB;
#endregion

namespace WLIB{
	public class WLIBData{
		public Dictionary<string,string> Data = new Dictionary<string,string>(); /*Данные внутри файла*/
		public string Path = ""; /*Путь до файла*/
		public string Mod = ""; /*Айди мода*/
 		public string Name = ""; /*Название файла*/
	}
	
	public class WLIBModification{
		public string ID = "";
		
		public WLIBData ModWlib; /* mod.wlib */
		public WLIBData BeautyWlib = null; /* beauty.wlib */
		public WLIBData SettingsWlib = null; /* settings.wlib */
		public WLIBData ProceduresWlib = null; /* procedures.wlib */
		public WLIBData ConfigWlib = null; /* config.wlib */
		public List<string> Procedures = new List<string>(); /* *.wpro */
		public Dictionary<string,WLIBData> Objects = new Dictionary<string,WLIBData>(); /* *.wobj */
		public List<string> Prefabs = new List<string>(); /* *.wpre */
		public Dictionary<string,WLIBData> Items = new Dictionary<string,WLIBData>(); /* *.witem */
		public Dictionary<string,WLIBData> Maps = new Dictionary<string,WLIBData>(); /* *.wmap */
		public Dictionary<string,WLIBData> Materials = new Dictionary<string,WLIBData>(); /* *.wmat */
		public Dictionary<string,WLIBData> Catridges = new Dictionary<string,WLIBData>(); /* *.wcat */
		public Dictionary<string,WLIBData> Customs = new Dictionary<string,WLIBData>(); /* *.wcus */
		public Dictionary<string,WLIBData> Liquids = new Dictionary<string,WLIBData>(); /* *.wliq */
		public Dictionary<string,WLIBData> Tools = new Dictionary<string,WLIBData>(); /* *.wtool */
		public Dictionary<string,WLIBData> Powers = new Dictionary<string,WLIBData>(); /* *.wpow */
		public Dictionary<string,WLIBData> Particles = new Dictionary<string,WLIBData>(); /* *.wpar */
		public Dictionary<string,WLIBData> Weather = new Dictionary<string,WLIBData>(); /* *.wweath */
		public ProfileModification PM = null;
	}
	
	public static class WLC{
		public static Dictionary<string,WLIBModification> WLIBMods = new Dictionary<string,WLIBModification>();
		
		/*Конвертирует string в char*/
		public static char ToChar(this string s){
			return char.Parse(s);
		}
		
		/*Работает как Split("") */
		public static string[] SplitAll(this string s){
			return s.ToCharArray().Select( c_ => c_.ToString()).ToArray();
		}
		
		/*Удаляет пробелы игнорируя " */
		public static string RemoveWhitespaces(this string s){
			bool NowQuotation = false;
			string[] split = s.SplitAll();
			string result = "";
			foreach(string s_ in split){
				if(s_ == "\""){
					result = result + s_;
					NowQuotation = !NowQuotation;
				}else{
					if(s_ == " "){
						if(NowQuotation){ result = result + s_; }
					}else{
						result = result + s_;
					}
				}
			}
			return result;
		}
		
		/*Конвертирует текстовой файл в WLIBData*/
		public static WLIBData ToWLIBData(this string path, WLIBModification mod = null){
			string[] data = File.ReadLines(path).ToArray();
			WLIBData wd = new WLIBData();
			
			Dictionary<string, string> d = new Dictionary<string,string>();
			foreach(string param in data){
				string result = param;
				result = result.RemoveWhitespaces();
				string[] dat = result.Split(":".ToChar());
				string param_ = dat[0].ToLower();
				dat = dat.Skip(1).ToArray();
				string values = String.Join("",dat);
				d.Add(param_,values);
			}
			
			wd.Data = d;
			wd.Path = path;
			if(mod!=null){ wd.Mod = mod.ID; }
			wd.Name = Path.GetFileName(path).ToLower();
			return wd;
		}
		
		/*Получить Index сравнивая s с array*/
		public static int GetIndexForError(this string s, Dictionary<string,string> array){
			string[] array_ = array.Keys.ToArray();
			for(int i = 0; i < array_.Length; i++){
				if(array_[i]==s){
					return i;
				}
			}
			
			Error("Cannot find string ["+s+"] position in array!");
			return -1;
		}
		
		public static bool IsEmpty(this string s){
			return String.IsNullOrEmpty(s);
		}
		
		/*Получить базовую строку из WLIBData*/
		public static string Get(this WLIBData w, string name){
			name = name.ToLower();
			string result = w.Data[name];
			if(result.IsEmpty()){
				result = "ERROR";
				Error("The variable ["+name+"] is completely empty!",w.Path,name.GetIndexForError(w.Data));
			}
			return result;
		}
		
		/*Получить строку из WLIBData*/
		public static string GetString(this WLIBData w, string name){
			string result = w.Get(name);
			if(result.Substring(0,1)!="\"" || result.Substring(result.Length - 1)!="\""){
				Error("The variable ["+name+"] is not a string!",w.Path,name.GetIndexForError(w.Data));
				result = "ERROR";
			}else{
				result = result.Remove(0,1);
				result = result.Remove(result.Length-1);
			}
			
			return result;
		}
		
		/*Добавляет файлы в мод (Не скриптовые)*/
		public static void AddFileToMod(this WLIBModification mod, string index, Dictionary<string,WLIBData> list){
			string basepath = mod.PM.Path;
			string[] paths = Directory.GetFiles(basepath,"*."+index,SearchOption.AllDirectories);
			foreach(string path in paths){
				string key = Path.GetFileName(path);
				if(list.ContainsKey(key)){
					Error("The element ["+mod.ID+":"+key+"] already exists! ["+path+" and "+list[key].Path+"]");
				}else{
					list.Add(key,path.ToWLIBData(mod));
				}
			}
		}
		
		/*Добавлят модификацию в список модификаций WLIB*/
		public static void AddModificationWLIB(ProfileModification pm){
			WLIBData mainfile = (pm.Path+"/mod.wlib").ToWLIBData();
			string ID = mainfile.GetString("id");
			if(ID.IsEmpty()){Error("The modification ["+pm.Name+", "+pm.Path+"] has an empty ID! The modification cannot be added."); return;}
			ID = ID.ToLower();
			if(WLIBMods.ContainsKey(ID)){Error("There is already a modification with the same ID ["+WLIBMods[ID].PM.Name+", "+WLIBMods[ID].PM.Path+"]! The modification cannot be added."); return;}
			WLIBModification mod = new WLIBModification();
			mod.ID = ID;
			mod.PM = pm;
			WLIBMods[ID] = mod;
			
			mod.AddFileToMod("witem",mod.Items);
			mod.AddFileToMod("wmap",mod.Maps);
			//mod.AddFileToMod("wpro",mod.Procedures);
			mod.AddFileToMod("wobj",mod.Objects);
			//mod.AddFileToMod("wpre",mod.Prefabs);
			mod.AddFileToMod("wmat",mod.Materials);
			mod.AddFileToMod("wcat",mod.Catridges);
			mod.AddFileToMod("wpar",mod.Particles);
			mod.AddFileToMod("wcus",mod.Customs);
			mod.AddFileToMod("wliq",mod.Liquids);
			mod.AddFileToMod("wtool",mod.Tools);
			mod.AddFileToMod("wpow",mod.Powers);
			mod.AddFileToMod("wweath",mod.Weather);
		}
		
		/*Отправляет ошибку*/
		public static void Error(string error = "Error string is missing!", string filepath = "", int position = -1){
			string result = error;
			if(filepath==null){filepath="";}
			
			if(filepath==""){
				if(position!=-1){
					result = result+" at ["+position+" line]";
				}
			}else{
			if(position!=-1){
					result = result+" at ["+filepath+", "+position+" line]";
				}else{
					result = result+" at ["+filepath+"]";
				}
			}
			
			WL.Print("[WLIB ERROR] "+result,WL.PrintType.All,true);
		}
		
	}
}