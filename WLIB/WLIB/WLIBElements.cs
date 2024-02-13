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
	public class WITEM{
		public string Name = "New WITEM"; /*Название объекта который можно заспавнить*/
		public string Description = ""; /*Описание объекта*/
		public string Category = ""; /*Категория в котором объект (если пустая значит спрятано)*/
		public string Object = "ppg:brick"; /*Сам объект*/
		public string GameID = ""; /*Айди + расположение в категории*/
		public string Icon = ""; /*Иконка объекта*/
		
		public string Mod = "";
		public string ID{get{return (GameID.IsEmpty()?Mod+":"+Name.ToID():Mod+":"+GameID); }}
		
		/*Процедуры*/
		public string p_OnSpawn = ""; /*Когда спавнят предмет*/
		public string p_OnDestroy = ""; /*Когда удаляют предмет*/
		public string p_OnLoad = ""; /*Когда загружается кнопка выбора предмета*/
	}
	
	public class WSPRITE{
		public string Mod = "";
		public string Path = ""; /*Путь до текстуры*/
		public float Size = 1; /*Размер текстуры (размер_текстуры*Size)*/
		public bool Pixelated = true; /*Отсутствует размытие?*/
		public string ID{get{return Mod+":"+Path;}}
	}
	
	public class WPREFAB{
		public string Name = "New WPREFAB";
		public string FileName = "";
		public string ID{get{return Mod+":"+(FileName.IsEmpty()?Name.ToID():FileName.ToID());}}
		public string Mod = "";
		public string Path = "";
		public GameObject Object{get{return this.GetObject();} set{Object = value;}}
		public WPROCEDURE Procedure = null;
		
		private GameObject Object_ = null;
		private bool ObjectHas = false;
		
		public GameObject GetObject(){
			if(this.ObjectHas == false){
				var result = this.ToGameObject();
				this.Object_ = result;
				ObjectHas = true;
				return result;
			}else{
				return this.Object_;
			}
		}
		
		/*Процедуры*/
		public string p_OnCreated = ""; /*Когда создан префаб*/
		public string p_OnDestroy = ""; /*Когда уничтожен префаб*/
	}
	
	public class WPROCEDURE{
		public string Name = "new_wprocedure"; /*Название*/
		public Dictionary<string,string> EntryFields = new Dictionary<string,string>(); /*Введённые переменные*/
		public Dictionary<string,WP_Value> Values = new Dictionary<string,WP_Value>(); /*Переменные использующиеся в процедуре*/
		public string Mod;
		public string Path;
		public List<string> Code = new List<string>();
		
		public bool Broken = false;
		public bool ThisPrefab = false;
		/*Экстравагантные*/
		public bool HasReturn = false; /*В процедуре есть return*/
		public string ReturnType = ""; /*Тип возращяемого*/
		
		public void Compile(){
			Broken = this.CheckErrors(ThisPrefab);
		}
	}
}