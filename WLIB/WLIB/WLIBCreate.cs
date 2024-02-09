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
	public static class WLCREATE{
		
		public static Dictionary<string,Sprite> Sprites = new Dictionary<string,Sprite>();
		public static Sprite ErrorSprite{get{return ModAPI.LoadSprite("Resources/error.png");}}
		
		public static void l_Resources(){
			/*Загрузка спрайтов*/
			foreach(WSPRITE sprite in WLC.Resources_Sprites.Values){
				Sprite result = ModAPI.LoadSprite(sprite.Path);
				if (result == null){
					result = ErrorSprite;
				}
				WL.Print(sprite.ID);
				Sprites.Add(sprite.ID,result);
			}
		}
		
		/*Загрузка создаваемых объектов*/
		public static void l_WITEM(WITEM element){	
			Modification spawnable = new Modification();
			spawnable.OriginalItem = ModAPI.FindSpawnable("Brick");
			spawnable.NameOverride = element.Name;
			spawnable.DescriptionOverride = element.Description;
			spawnable.CategoryOverride = ModAPI.FindCategory("Misc.");
			spawnable.NameToOrderByOverride = element.GameID;
			spawnable.AfterSpawn = (Instance) => {};

			if(!element.Icon.IsEmpty()){
				spawnable.ThumbnailOverride = element.Icon.ToSprite();
			}
			
			ModAPI.Register( spawnable );
			
		}
		
		public static void CREATE(){
			l_Resources();
			
			foreach(WITEM element in WLC.Elements_WITEM.Values.ToArray()){
				l_WITEM(element);
			}
		}
		
	}
}