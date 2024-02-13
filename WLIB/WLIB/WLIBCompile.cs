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
using System.Text;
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
		public Dictionary<string,WPROCEDURE> Procedures = new Dictionary<string,WPROCEDURE>(); /* *.wpro */
		public Dictionary<string,WPROCEDURE> Prefabs = new Dictionary<string,WPROCEDURE>(); /* *.wpre */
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
		public static WLIBModification PPG{get{return WLIBMods["ppg"];}}
		
		public static Dictionary<string,WLIBModification> WLIBMods = new Dictionary<string,WLIBModification>();
		
		public static Dictionary<string,WPREFAB> Elements_WPREFABS = new Dictionary<string,WPREFAB>();
		public static Dictionary<string,WITEM> Elements_WITEM = new Dictionary<string,WITEM>();
		
		public static Dictionary<string,WSPRITE> Resources_Sprites = new Dictionary<string,WSPRITE>();
		
		public static Dictionary<string,string> IDtoSpawnableAssetID = new Dictionary<string,string>(){};
		
		/*Получить спайт из ID*/
		public static Sprite ToSprite(this string id){
			bool has = WLCREATE.Sprites.ContainsKey(id);
			Sprite result = (has?WLCREATE.Sprites[id]:WLCREATE.ErrorSprite);
			if(!has){Error("Unable to find texture under with ID ["+id+"]!");}
			return result;
		}
		
		/*Получает SpawnableAsset из WPREFAB*/
		public static SpawnableAsset ToSpawnableAsset(WPREFAB w){
			if(w==null){ return null;}
			GameObject prefab = w.Object;
			SpawnableAsset sa =  ScriptableObject.CreateInstance<SpawnableAsset>();
			sa.Prefab = prefab;
			return sa;
		}
		
		/*Получить WPREFAB по ID*/
		public static WPREFAB GetWPREFAB(string id){
			if(Elements_WPREFABS.ContainsKey(id)){
				return Elements_WPREFABS[id];
			}else{
				Error("Cannot find game object ["+id+"]!");
				return null;
			}
		}
		
		/*Скомпилировать объект*/
		public static GameObject ToGameObject(this WPREFAB w){
			GameObject result = null;
			
			if(w.Mod == "ppg"){
				SpawnableAsset sa = ModAPI.FindSpawnable(IDtoSpawnableAssetID[w.FileName]);
				if(sa==null){
					Error("Cannot find the game object ["+w.FileName+"] in the People Playground files!");
				}else{
					result = sa.Prefab;
				}
			}else{
				if(WLCREATE.CompiledPrefabs.ContainsKey(w.ID)){
					return WLCREATE.CompiledPrefabs[w.ID];
				}else{
					result = w.RunPrefab();
					WLCREATE.CompiledPrefabs.Add(w.ID,result);
				}
			}
			
			return result;
		}
		
		#region ToLatin
			private static string Cyrillic = "AaБбВвГгДдЕеЁёЖжЗзИиЙйКкЛлМмНнОоПпРрСсТтУуФфХхЦцЧчШшЩщЪъЫыЬьЭэЮюЯя!?\"№;%:*()+-=#@$^&{}[]/\\~`";
			private static string Latin = "A|a|B|b|V|v|G|g|D|d|E|e|E|e|J|j|Z|z|I|i|I|i|K|k|L|l|M|m|N|n|O|o|P|p|R|r|S|s|T|t|Y|y|F|f|H|h|C|c|CH|ch|JH|jh|JS|js|||||||E|e|Y|y|IA|ia|||||||||||||||||||||||||||";
			private static Dictionary<char, string> mLookup;
		#endregion
		/*Превращает русские буквы в английские*/
		public static string ToLatin(this string russian){
			if (mLookup == null) {
				mLookup = new Dictionary<char, string>();
				var replace = Latin.Split('|');
				for (int ix = 0; ix < Cyrillic.Length; ++ix) {
					mLookup.Add(Cyrillic[ix], replace[ix]);
				}
			}
			var buf = new StringBuilder(russian.Length);
			foreach (char ch in russian) {
				if (mLookup.ContainsKey(ch)) buf.Append(mLookup[ch]);
				else buf.Append(ch);
			}
			return buf.ToString();
		}
		
		/*Превращает в строку айди*/
		public static string ToID(this string s){
			string result = s.Replace(" ","_").ToLower();
			result = result.ToLatin();
			return result;
		}
		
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
				string values = String.Join(":",dat);
				d.Add(param_,values);
			}
			
			wd.Data = d;
			wd.Path = path;
			if(mod!=null){ wd.Mod = mod.ID; }
			wd.Name = path.GetFileName().ToLower();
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
		
		/*Проверить строку на пустоту*/
		public static bool IsEmpty(this string s){
			return String.IsNullOrEmpty(s);
		}
		
		/*Получить базовую строку из WLIBData*/
		public static string Get(this WLIBData w, string name){
			name = name.ToLower();
			if(!w.Data.ContainsKey(name)){
				return ":EMPTY:";
			}
			string result = w.Data[name];
			if(result.IsEmpty()){
				Error("The variable ["+name+"] is completely empty!",w.Path,name.GetIndexForError(w.Data));
				return ":EMPTY:";
			}
			return result;
		}
		
		/*Получить строку из WLIBData*/
		public static string GetString(this WLIBData w, string name){
			string result = w.Get(name);
			if(result!=":EMPTY:"){
				if((result.Substring(0,1)!="\"" || result.Last()!="\"")){
					Error("The variable ["+name+": "+result+"] is not a string! Need at the beginning and at the end string (\")!",w.Path,name.GetIndexForError(w.Data));
					result = "ERROR";
				}else{
					result = result.Remove(0,1);
					result = result.Remove(result.Length-1);
				}
			}
			
			return result;
		}
		
		/*Получить число из WLIBData*/
		public static float GetFloat(this WLIBData w, string name){
			string result = w.Get(name).Replace("\"","").Replace(",",".");
			float f = WL.EmptyNumber;
			if(result!=":EMPTY:"){
				if (float.TryParse(result, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out f) == false)
				{
					Error("The variable ["+name+": "+result+"] cannot be converted to float!");
					f = WL.ErrorNumber;
				}
			}
			
			return f;
		}
		
		/*Получить целое число из WLIBData*/
		public static int GetInt(this WLIBData w, string name){
			string result = w.Get(name).Replace("\"","").Replace(",",".");
			int i = WL.EmptyNumber;
			if(result!=":EMPTY:"){
				if (int.TryParse(result, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out i) == false)
				{
					Error("The variable ["+name+": "+result+"] cannot be converted to int!");
					i = WL.ErrorNumber;
				}
			}
			
			return i;
		}
		
		public static List<string> StringBoolTrue = new List<string>() {"true","yes","on","truth","truly","really","right","enable","enabled","да","правда","включено","включить","тру"};
		public static List<string> StringBoolFalse = new List<string>() {"false","no","off","lie","falsity","disable","disabled","нет","ложь","выключено","выключить","фалзе","фолзе"};
		/*Получить bool из WLIBData*/
		public static bool? GetBool(this WLIBData w, string name){
			string result = w.Get(name).Replace("\"","");
			string result_ = result;
			bool? b = null;
			if(result!=":EMPTY:"){
				result = result.ToLower();
				if(StringBoolTrue.Contains(result)){b=true;}
				else if(StringBoolFalse.Contains(result)){b=false;}
				else{
					Error("The variable ["+name+": "+result_+"] cannot be converted to boolean!");
				}
			}
			
			return b;
		}
		
		/*Проверяет на наличие ненужных символов в названии файла*/
		private static List<string> AcceptsSymbolsForFileName = new List<string>() {"a","b","c","d","e","f","g","h","i","j","k","l","m","n","o","p","q","r","s","t","u","v","w","x","y","z","0","1","2","3","4","5","6","7","8","9","_","-"};
		public static string NormalFileName(this string s){
			string[] chars = s.SplitAll();
			bool HasChar = false;
			foreach(string chr in chars){
				if(!(AcceptsSymbolsForFileName.Contains(chr,StringComparer.OrdinalIgnoreCase))){
					HasChar = true;
				}
			}
			if(HasChar){
				Error("There are forbidden characters in the file name ["+s+"]! Allowed characters [abcdefghijklmnopqrstuvwxyz0123456789_-]!");
				return "ERROR";
			}
			return s;
		}
		
		/*Проверяет строку на наличие ( )*/
		public static bool ItsNameForProcedure(this string s){
			string[] chars = s.SplitAll();
			bool Has1 = false, Has2 = false;
			foreach(string c in chars){
				if(c=="("){
					if(Has1){
						Error("There are too many \"(\" in the name of the procedure ["+s+"]!");
						return false;
					}else{
						Has1 = true;
					}
				}
				if(c==")"){
					if(Has2){
						Error("There are too many \")\" in the name of the procedure ["+s+"]!");
						return false;
					}else{
						Has2 = true;
					}
				}
			}
			return (Has1 && Has2);
		}
		
		/*Прочитать строки в файле и вернуть их как List<string>*/
		public static List<string> ReadLines(this string path){
			return File.ReadLines(path).ToList();
		}
		
		/*Получить название файла по пути без индекса*/
		public static string GetFileName(this string path){
			string result = Path.GetFileName(path);
			return result.Split(".".ToChar())[0];
		}
		
		/*Добавляет файлы в мод (Не скриптовые)*/
		public static void AddFileToMod(this WLIBModification mod, string index, Dictionary<string,WLIBData> list){
			string basepath = mod.PM.Path;
			string[] paths = Directory.GetFiles(basepath,"*."+index,SearchOption.AllDirectories);
			foreach(string path in paths){
				string key = path.GetFileName().NormalFileName();
				if(key!="ERROR"){
					if(list.ContainsKey(key)){
						Error("The element ["+mod.ID+":"+key+"] already exists! ["+path+" and "+list[key].Path+"]");
					}else{
						list.Add(key,path.ToWLIBData(mod));
					}
				}
			}
		}

		/*Получает последний символ строки*/
		public static string Last(this string s){
			if(s.Length==0){return "";}
			return s.Substring(s.Length-1);
		}
		
		/*Добавляет файлы в мод (скриптовые)*/
		public static void AddFileToModProcedure(this WLIBModification mod, string index){
			bool ItsPrefab = (index=="wpre");
			string basepath = mod.PM.Path;
			string[] paths = Directory.GetFiles(basepath,"*."+index,SearchOption.AllDirectories);
			foreach(string path in paths){
				bool ItsError = false;
				string key = (ItsPrefab?path.GetFileName().NormalFileName():path.GetFileName());
				if(!ItsPrefab && !key.ItsNameForProcedure()){ItsError = true; Error("The name of the procedure ["+key+"] is non-correct! Probably missing parentheses!");}
				string[] name_array = key.Replace(")","").Split("(".ToChar());
				if(!ItsPrefab){
					key = name_array[0];
					key = key.NormalFileName();
				}
				Dictionary<string,WPROCEDURE> list = (ItsPrefab?mod.Prefabs:mod.Procedures); 
				if(key!="ERROR" && !ItsError){
					if(list.ContainsKey(key)){
						Error("The element (procedure) ["+mod.ID+":"+key+"] already exists! ["+path+" and "+list[key].Path+"]");
					}else{
						WPROCEDURE proc = new WPROCEDURE();
						bool HasError = false;
						if(!ItsPrefab){
							if(name_array[1].Last()==","){
								HasError = true;
								Error("In a procedure ["+mod.ID+":"+key+"], incoming variables cannot end with \",\"!");
							}else{
								string[] fields = name_array[1].Split(",".ToChar());
								Dictionary<string,string> fields_result = new Dictionary<string,string>();
								foreach(string field in fields){
									string[] f = field.Split(" ".ToChar());
									if(f.Length!=0 && f.Length!=1){
										string val_ = "", typ_ = "";
										if(f[0]==""){
											if(f[1]==""){
												HasError = true;
												Error("Incorrectly set the input variables to the procedure ["+mod.ID+":"+key+"]!");
											}else{
												if(f[2]==""){
													HasError = true;
													Error("Incorrectly set the input variables to the procedure! ["+mod.ID+":"+key+"]");
												}else{
													val_ = f[2];
													typ_ = f[1];
												}
											}
										}else{
											if(f[1]==""){
												HasError = true;
												Error("Incorrectly set the input variables to the procedure! ["+mod.ID+":"+key+"]");
											}else{
												val_ = f[0];
												typ_ = f[1];
											}
										}
									
										if(fields_result.ContainsKey(val_)){
											HasError = true;
											Error("The input variable ["+val_+"] is already such in the procedure ["+mod.ID+":"+key+"]!");
										}else{
											fields_result.Add(val_,typ_);
										}
									}	
								}
								if(fields_result.Count>16){HasError = true; Error("No more than 16 variables can be loaded into a procedure ["+mod.ID+":"+key+"]!");}else{
								proc.EntryFields = fields_result;}
							}
						}
						
						if(!HasError){
						
						proc.Name = key;
						proc.Mod = mod.ID;
						proc.Path = path;
						List<string> c = new List<string>();
						foreach(string c_ in path.ReadLines()){
							c.Add(c_.Split("#".ToChar())[0]); /*Удаление комментариев*/
						}
						proc.Code = c;
						proc.ThisPrefab = ItsPrefab;
						proc.Compile();
						
						if(proc.Broken){Error("Procedure/Prefab ["+mod.ID+":"+key+"] could not be loaded due to a broken script!");}else{
						if(ItsPrefab&&(!proc.HasReturn || proc.ReturnType!="prefab")){Error("Prefab ["+mod.ID+":"+key+"] does not contain a 'return' or the return is not of prefab type!");}else{
						list.Add(key,proc);}}}
					}
				}
			}
			
		}
		
		/*Добавляет ресурсы из мода в WLIB*/
		public static void AddFileToModResource(this WLIBModification mod, string index){
			string basepath = mod.PM.Path;
			string[] paths = Directory.GetFiles(basepath,"*."+index,SearchOption.AllDirectories);
			foreach(string path in paths){
				if(index=="png"){
					WLCC.c_WSPRITE(path,mod);
				}
			}
		}
		
		/*Берёт ресурсы из мода в WLIB*/
		public static void AddModificationWLIBResources(WLIBModification mod){
			mod.AddFileToModResource("png");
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
			mod.AddFileToModProcedure("wpro");
			mod.AddFileToModProcedure("wpre");
			mod.AddFileToMod("wmat",mod.Materials);
			mod.AddFileToMod("wcat",mod.Catridges);
			mod.AddFileToMod("wpar",mod.Particles);
			mod.AddFileToMod("wcus",mod.Customs);
			mod.AddFileToMod("wliq",mod.Liquids);
			mod.AddFileToMod("wtool",mod.Tools);
			mod.AddFileToMod("wpow",mod.Powers);
			mod.AddFileToMod("wweath",mod.Weather);
			
			AddModificationWLIBResources(mod);
		}
		
		/*Скомпилировать элементы WITEM*/
		public static void CompileWITEM(WLIBModification mod){
			foreach(WLIBData data in mod.Items.Values.ToArray()){
				WLCC.c_WITEM(data);
			}
		}
		
		/*Скомпилировать элементы WPREFAB*/
		public static void CompileWPREFAB(WLIBModification mod){
			foreach(WPROCEDURE data in mod.Prefabs.Values.ToArray()){
				WLCC.c_WPREFAB(data);
			}
		}
		
		/*Скомпилировать полученные элементы*/
		public static void Compile(){
			foreach(WLIBModification mod in WLIBMods.Values.ToArray()){
				CompileWPREFAB(mod);
				CompileWITEM(mod);
			}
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
			
			Debug.LogError("[WLIB ERROR] "+result);
		}
		
	}
}