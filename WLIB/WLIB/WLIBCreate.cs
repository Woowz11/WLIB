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
using System.Threading.Tasks;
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
		
		public static bool LoadedVanillaPrefabs = false;
		/*Добавление одного префаба из ppg*/
		public static void CreatePPG_AddPrefab(WLIBModification mod, string Name){
			string id = Name.ToID();
			WL.Print("ADD "+id+" NAME:"+Name);
			WLC.IDtoSpawnableAssetID.Add(id,Name);
			WPREFAB prefab = new WPREFAB();
			prefab.Mod = "ppg";
			prefab.Name = Name;
			prefab.FileName = id;
			var TEST = prefab.ID;
			WLC.Elements_WPREFABS.Add(prefab.ID,prefab);
		}
		
		/*Добавление префабов в модификацию ppg*/
		public static void CreatePPG_AddPrefabs(WLIBModification mod){
			if(!LoadedVanillaPrefabs){
			CatalogBehaviour c = GameObject.Find("Canvas/Catalog").GetComponent<CatalogBehaviour>();
			HashSet<SpawnableAsset> splist = c.GetValue_<HashSet<SpawnableAsset>>("spawnableSet");
			foreach (SpawnableAsset sa in splist){
				if(sa.GetValue_<ModMetaData>("RelevantModMetadata")==null){
					CreatePPG_AddPrefab(mod,sa.name);
				}
			}
			LoadedVanillaPrefabs = true;
			}
		}
		
		/*Создание модификации ppg*/
		public static void CreatePPG(){
			ProfileModification pm = new ProfileModification();
			WLIBModification mod = new WLIBModification();
			mod.PM = pm;
			pm.Name = "People Playground";
			pm.ID = "ppg";
			pm.SteamID = WL.GameID;
			pm.Author = "Studio Minus";
			pm.GameVersion = WL.GameVersion;
			pm.ModVersion = "0.0.1";
			pm.Active = true;
			pm.Local = true;
			pm.NeedWLIB = true;
			pm.State = WL.ModState.Success;
			CreatePPG_AddPrefabs(mod);
			WLC.WLIBMods[pm.ID] = mod;
		}
		
		public static void l_Resources(){
			/*Загрузка спрайтов*/
			foreach(WSPRITE sprite in WLC.Resources_Sprites.Values){
				Sprite result = ModAPI.LoadSprite(sprite.Path);
				if (result == null){
					result = ErrorSprite;
				}
				Sprites.Add(sprite.ID,result);
			}
		}
		
		/*Загрузка создаваемых объектов*/
		public static void l_WITEM(WITEM element){	
			Modification spawnable = new Modification();
			spawnable.NameOverride = element.Name;
			spawnable.DescriptionOverride = element.Description;
			spawnable.ThumbnailOverride = (element.Icon.IsEmpty()?ModAPI.LoadSprite("Resources/empty.png"):element.Icon.ToSprite());
			spawnable.CategoryOverride = ModAPI.FindCategory("Misc.");
			spawnable.NameToOrderByOverride = element.GameID;
			SpawnableAsset sa = WLC.ToSpawnableAsset(WLC.GetWPREFAB(element.Object));
			if(sa!=null){spawnable.OriginalItem = sa;}
			spawnable.AfterSpawn = (Instance) => {};
			
			ModAPI.Register( spawnable );
		}
		
		public static void CREATE(){
			CreatePPG();
			l_Resources();
			
			foreach(WITEM element in WLC.Elements_WITEM.Values.ToArray()){
				l_WITEM(element);
			}
		}
		
	}
}