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
#endregion

namespace WLIB{
	
	public class ProfileModification{
		public string Name = ""; /*Название модификации*/
		public Sprite Icon; /*Иконка модификации*/
		public string ID = ""; /*Айди модификации*/
		public long SteamID = 0; /*Айди модификации в Steam*/
		public string Description = ""; /*Описание модификации*/
		public string Author = ""; /*Авторы модификации*/
		public string GameVersion = ""; /*Указанная версия игры у модификации*/
		public string ModVersion = ""; /*Версия модификации*/
		public string[] Tags = new string[]{}; /*Теги модификации*/
		public string[] Scripts = new string[]{}; /*Скрипты модификации*/
		public string EntryPoint = "?.?"; /*Главные Namespace и Class модификации*/
		public bool Active = false; /*Включена модификация у игрока?*/
		public bool Local = false; /*Модификация находится в папке Mods*/
		public bool Published = false; /*Модификация опубликована*/
		public bool NeedWLIB = false; /*Нужна ли модификации WLIB?*/
		public WL.ModState State = WL.ModState.Success; /*Состояние модификации*/
		public string Error = ""; /*Ошибка модификации если есть*/
		public string Path = ""; /*Расположение до модификации*/
	}
	
	public static class WL{ /*Функции библиотеки*/
		public static Dictionary<string,ProfileModification> Mods = new Dictionary<string,ProfileModification>(); /*Список установленых модов*/
		public static long GameID = 1118200; /*Айди People Playground*/
		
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
		
		/*Конвертирует список объектов в список строк*/
		public static string[] ConvertArrayToStringArray(object[] array){
			List<string> result = new List<string>;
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
		
		/*Проверить файл это модификация для People Playground*/
		public static bool FileIsMod(string path){
			return (FileIsDictionary(path) && Directory.Exists(path+"/mod.json"));
		}
		
		/*Обновить список установленых модов*/
		public static void UpdateDictionaryMods(){
			Print("UPDATEDICTIONARYMODS");
			/*foreach (string file in GetFiles(PathDataSteamMods)){
				if(FileIsMod(file)){
					Print(file);
				}else{
					Print("NO MOD: "+file);
				}
			}*/
			
			Print(GetDirectories(PathDataMods));
			foreach (string file in GetDirectories(PathDataMods)){
				/*if(FileIsMod(file)){
					Print(file);
				}else{
					Print("NO MOD: "+file);
				}*/
				Print(file);
			}
		}
		
		/*Получить профиль модификации из пути*/
		public static ProfileModification GetModificationProfile(string path = null, bool steam = false){
			return null;
		}
		
		/*Установка модификации*/
		public static void InstallModification(ProfileModification pfm=null){
			if(pfm==null){pfm=GetModificationProfile();}
			Print(PathDataGame);
			Print(PathDataSteam);
			Print(PathDataSteamMods);
			Print(PathDataMods);
			Print("[WLIB] WLIB Installed!");
		}
				
		/*Отправка сообщения*/
		public static void Print(object sendable, WL.PrintType printtype = WL.PrintType.All){
			string sendablestirng = sendable.ToString();
			if(printtype==WL.PrintType.All){sendablestirng = "[WLIB Print] "+sendablestirng;}
			if(printtype==WL.PrintType.Game || printtype==WL.PrintType.All){ModAPI.Notify(sendablestirng);}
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
	}
}