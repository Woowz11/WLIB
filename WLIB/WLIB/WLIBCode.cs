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
using System.Threading;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Newtonsoft.Json;
using JetBrains.Annotations;
using WLIB;
#endregion

namespace WLIB{
	
	public class ProfileModification{
		public string Name = ""; /*Название модификации*/
		public string DLLName = ""; /*Название DLL файла мода*/
		public Sprite Icon; /*Иконка модификации*/
		public string IconPath = ""; /*Позиция до иконки*/
		public string ID = ""; /*Айди модификации*/
		public long SteamID = 0; /*Айди модификации в Steam*/
		public string Description = ""; /*Описание модификации*/
		public string DescriptionRich = ""; /*Описание модификации из README.txt*/
		public string Author = ""; /*Авторы модификации*/
		public long AuthorID = 0; /*Айди автора в Steam*/
		public string GameVersion = ""; /*Указанная версия игры у модификации*/
		public string ModVersion = ""; /*Версия модификации*/
		public string[] Tags = new string[]{}; /*Теги модификации*/
		public string[] Scripts = new string[]{}; /*Скрипты модификации*/
		public string EntryPoint = "?.?"; /*Главные Namespace и Class модификации*/
		public bool Active = false; /*Включена модификация у игрока?*/
		public bool Local = false; /*Модификация находится в папке Mods*/
		public bool Published{ get{return !Local;} } /*Опубликован ли мод?*/
		public bool NeedWLIB = false; /*Нужна ли модификации WLIB?*/
		public WL.ModState State = WL.ModState.Success; /*Состояние модификации*/
		public string Error = null; /*Ошибка модификации если есть*/
		public string Path = ""; /*Расположение до модификации*/
		public string Location{ get{return Path+"/mod.json";} } /*Расположение до модификации + mod.json*/
	}
	
	public static class WL{ /*Функции библиотеки*/
		public static Dictionary<string,ProfileModification> Mods = new Dictionary<string,ProfileModification>(); /*Список установленых модов*/
		public static long GameID = 1118200; /*Айди People Playground*/
		public static string GameVersion = "";//{get{return GameVersion.Version;}}
		
		#region Assembly'
		//public static Assembly A_JsonUtility = Assembly.LoadFrom("UnityEngine.JSONSerializeModule.dll");
		#endregion
		
		#region PathFunctions
		
		public static string PathData{ /*Получить позицию папки "People Playground_Data"*/
			get{ return Application.dataPath; }
		}
		
		public static string PathDataGame{ /*Получить позицию папки с игрой*/
			get{ return PathData.Combine(".."); }
		}
		
		public static string PathDataSteam{ /*Получить позицию Steam*/
			get{ return PathDataGame.Combine("../.."); }
		}
		
		public static string PathDataSteamMods{ /*Получить позицию модов мастерской Steam*/
			get{ return PathDataSteam.Combine("workshop/content/"+GameID.ToString()); }
		}
		
		public static string PathDataMods{ /*Получить позицию папки "Mods"*/
			get{ return PathDataGame.Combine("Mods"); }
		}
		
		/*Соеденить пути*/
		public static string Combine(this string path, string path_tag){
			return Path.GetFullPath(Path.Combine(path,path_tag));
		}
		
		#endregion
		
		/*Применить переменную к закрытым переменным*/
	    public static void SetValue_(this object component, string variableName, object newValue)
		{
			var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
			FieldInfo field = component.GetType().GetFields(flags).FirstOrDefault((FieldInfo f) => f.Name == variableName);
			if (field == null)
			{
				WLC.Error("variable ["+variableName+"] not found");
				return;
			}
			field.SetValue(component, newValue);
		}
		
		/*Float в Int*/
		public static int ToInt(this float i){
			return (int)Math.Round(i);
		}

		/*Взять переменную из закрытых переменных*/
		public static T GetValue_<T>(this object component, string fieldName)
		{
			var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			var field = component.GetType().GetFields(flags).FirstOrDefault((FieldInfo f) => f.Name == fieldName);
			var result = field.GetValue(component);
			return (T)result;
		}
		
		/*Вызывает статичную функцию из DLL*/
		public static object InvokeAssemblyStatic(Assembly A, string type, string method, Type[] parameters_base = null, object[] parameters = null){
			Type type_ = A.GetType(type);
			var method_ = type_.GetMethod(type,parameters_base);
			return (object)method_.Invoke(null,parameters);
		}

		/*Конвертирует String в Long*/
		public static long ToLong(this string s){
			return (long)Convert.ToDouble(s);
		}
		
		/*Получить текст из файла*/
		public static string ReadFile(string path){
			return File.ReadAllText(path);
		}
		
		/*Конвертирует список объектов в список строк*/
		public static string[] ConvertArrayToStringArray(object[] array){
			List<string> result = new List<string>();
			foreach(object item in array){
				result.Add(item.ToString());
			}
			return result.ToArray();
		}
		
		/*Получить все файлы из пути*/
		public static string[] GetDirectories(string path){
			DirectoryInfo di = new DirectoryInfo(path);
			return ConvertArrayToStringArray(di.GetDirectories());
		}
		
		/*Проверить файл это папка или нет*/
		public static bool FileIsDictionary(string path){
			return (File.GetAttributes(path).HasFlag(FileAttributes.Directory));
		}
		
		/*Проверить на наличие файла*/
		public static bool HasFile(string path){
			return File.Exists(path);
		}
		
		/*Проверить файл это модификация для People Playground*/
		public static bool FileIsMod(string path){
			return (FileIsDictionary(path) && HasFile(path+"/mod.json"));
		}
		
		/*Добавляет модификацию в список Mods*/
		public static void AddFileToModsList(string path, bool steam = false){
			ProfileModification PM = new ProfileModification();
			PM.Path = path;
			PM.Local = !steam;
			PM.NeedWLIB = HasFile(path+"/mod.wlib");
			ModMetaData MMD = GetModMetaData(path, steam);
			PM.Name = MMD.Name;
			PM.Author = MMD.Author;
			PM.Active = MMD.Active;
			PM.AuthorID = MMD.CreatorUGCIdentity.ToLong();
			PM.EntryPoint = MMD.EntryPoint;
			PM.Error = MMD.Errors;
			PM.GameVersion = MMD.GameVersion;
			PM.ModVersion = MMD.ModVersion;
			PM.State = (MMD.Suspicious?ModState.Suspicious:(MMD.HasErrors?ModState.Error:ModState.Success));
			PM.Scripts = MMD.Scripts;
			PM.Tags = MMD.Tags;
			PM.IconPath = MMD.ThumbnailPath;
			PM.SteamID = MMD.UGCIdentity.ToLong();
			//PM.UniqueName = MMD.GetUniqueName(); <-- DLLName
			
			if(PM.NeedWLIB){
				WLC.AddModificationWLIB(PM);
			}
			
			Mods.Add(path,PM);
		}
		
		/*Получить ModMetaData из пути модификации*/
		public static ModMetaData GetModMetaData(string path, bool steam = false){
			if(!steam){
				string pathbase = path.Combine("../..");
				path = path.Replace(pathbase,"");
				path = path.Substring(1);
			}
			return ModLoader.LoadedMods.Where(obj => obj.MetaLocation == path).SingleOrDefault();
		}
		
		/*Обновить список установленых модов*/
		public static void UpdateDictionaryMods(){
			Mods = new Dictionary<string,ProfileModification>();
			foreach (string file in GetDirectories(PathDataSteamMods)){
				if(FileIsMod(file)){
					AddFileToModsList(file,true);
				}
			}

			foreach (string file in GetDirectories(PathDataMods)){
				if(FileIsMod(file)){
					AddFileToModsList(file);
				}
			}
			
			WLC.Compile();
		}
		
		/*Получить профиль модификации из пути*/
		public static ProfileModification GetModificationProfile(string ID = "NEED_FIX_THIS", GetModProfileType getmodprofiletype = GetModProfileType.ID){
			return null;
		}
				
		/*Отправка сообщения*/
		public static void Print(object sendable, WL.PrintType printtype = WL.PrintType.All, bool DontAddWLIBPRINT = false){
			if(sendable==null){sendable="null";}
			string sendablestirng = sendable.ToString();
			if(printtype==WL.PrintType.Game || printtype==WL.PrintType.All){ModAPI.Notify(sendablestirng);}
			if(printtype==WL.PrintType.All && !DontAddWLIBPRINT){sendablestirng = "[WLIB Print] "+sendablestirng;}
			if(printtype==WL.PrintType.Info || printtype==WL.PrintType.All){Debug.Log(sendablestirng);}
		}
		
		/*Типы сообщений которые можно отправить*/
		public enum PrintType{
			Game, /*Только игровое*/
			Info, /*Только консольное*/
			All /*Игровое и консольное*/
		}
		
		/*Состояние модификации*/
		public enum ModState{
			Success, /*Без ошибок*/
			Suspicious, /*Подозрительный*/
			Error /*С ошибкой*/
		}
		
		/*Способы получения профиля*/
		public enum GetModProfileType{
			ID, /*По айди WLIB*/
			Steam, /*По айди из Workshop Steam*/
			EntryPoint, /*По Entry Point*/
			Name, /*По названию*/
			Index /*По расположению*/
		}
	}
}