using DevInterface;
using MonoMod.RuntimeDetour;
using RegionKit.API;
using RegionKit.Modules.Objects.AdvancedShaderController;

namespace RegionKit.Modules.Objects;
///<inheritdoc/>
[RegionKitModule(nameof(Enable), nameof(Disable), nameof(Setup), moduleName: "MiscObjects")]
public static class _Module
{
	private static List<Hook> __objectHooks = [];
	internal static void Setup()
	{
		//NewEffects/
		//NewObjects.Hook();
		SpikeSetup.Apply();
		RegisterFullyManagedObjectType(ColouredLightSource.__fields, typeof(ColouredLightSource), null, _Enums.DecorationsCategory);
		RegisterFullyManagedObjectType(Drawable.__fields, typeof(Drawable), _Enums.FreeformDecalOrSprite, _Enums.DecorationsCategory);
		List<ManagedField> shroudFields =
		[
			new Vector2ArrayField("quad", 4, true, Vector2ArrayField.Vector2ArrayRepresentationType.Polygon, Vector2.zero, Vector2.right * 20f, (Vector2.right + Vector2.up) * 20f, Vector2.up * 20f)
		];
		RegisterFullyManagedObjectType([.. shroudFields], typeof(Shroud), _Enums.Shroud, _Enums.DecorationsCategory);

		List<ManagedField> fanFields =
		[
			new FloatField("speed", 0f, 1f, 0.6f,0.01f, ManagedFieldWithPanel.ControlType.slider, "Speed"),
			new FloatField("scale", 0f, 1f, 0.3f,0.01f, ManagedFieldWithPanel.ControlType.slider, "Scale"),
			new FloatField("depth", 0f, 1f, 0.3f,0.01f, ManagedFieldWithPanel.ControlType.slider, "Depth")
		];
		RegisterFullyManagedObjectType([.. fanFields], typeof(SpinningFan), _Enums.SpinningFan, _Enums.DecorationsCategory);

		List<ManagedField> steamFields =
		[
			new FloatField("f1", 0f, 1f, 0.5f,0.01f, ManagedFieldWithPanel.ControlType.slider, "Duration"),
			new FloatField("f2", 0f,1f,0.5f,0.01f, ManagedFieldWithPanel.ControlType.slider, "Frequency"),
			new FloatField("f3", 0f,1f,0.5f,0.01f, ManagedFieldWithPanel.ControlType.slider, "Lifetime"),
			new Vector2Field("v1", new Vector2(0f,45f), Vector2Field.VectorReprType.line)
		];
		RegisterFullyManagedObjectType([.. steamFields], typeof(SteamHazard), _Enums.SteamHazard, _Enums.GameplayCategory);

		RegisterManagedObject(new SpikeObj());

		RegisterManagedObject<RoomBorderTeleport, BorderTpData, ManagedRepresentation>(_Enums.RoomBorderTP, _Enums.GameplayCategory);
		RegisterEmptyObjectType<WormgrassRectData, ManagedRepresentation>(_Enums.WormgrassRect, _Enums.GameplayCategory);
		RegisterManagedObject<PlacedWaterFall, PlacedWaterfallData, ManagedRepresentation>(_Enums.PlacedWaterfall, _Enums.DecorationsCategory);
		RegisterManagedObject<ColorifierUAD, ShortcutColorifierData, ManagedRepresentation>(_Enums.ShortcutColor, _Enums.DecorationsCategory);

		__objectHooks = new List<Hook>
		{
			//new Hook(typeof(Room).GetMethodAllContexts(nameof(Room.Loaded)), typeof(_Module).GetMethodAllContexts(nameof(Room_Loaded))),
			//new Hook(typeof(GHalo).GetMethodAllContexts("get_Speed"), _mt.GetMethodAllContexts(nameof(halo_speed)))
		};
		WaterSpout.Register();
		PopupsMod.Register();

		RegisterManagedObject<ShortcutCannon, shortcutCannonData, ShortcutCannonRepresentation>(_Enums.ShortcutCannon, _Enums.GameplayCategory);
		RegisterManagedObject<CameraNoise, CameraNoise.CameraNoiseData, ManagedRepresentation>(_Enums.CameraNoise, _Enums.DecorationsCategory);
		RegisterManagedObject<SlugcatEyeSelector, SlugcatEyeSelectorData, ManagedRepresentation>(_Enums.SlugcatEyeSelector, _Enums.DecorationsCategory);
		RegisterFullyManagedObjectType(
			[
				new IntegerField("reqkarma", 0, 9, 0, displayName:"Req Karma"),
				new IntegerField("reqkarmacap", 0, 9, 9, displayName:"Req Karma Cap"),
				new IntegerField("setkarma", -1, 9, 9, displayName:"New Karma"),
				new IntegerField("setkarmacap", -1, 9, -1, displayName:"New Karma Cap"),
				new EnumField<BigKarmaShrine.direction>("direction", BigKarmaShrine.direction.Any, displayName:"Direction"),
				new Vector2Field("radius", Vector2.up * 134.5f, Vector2Field.VectorReprType.circle),
				new BooleanField("superslow", false, displayName:"Super Slowdown"),
				new BooleanField("sprite", true, displayName:"Use Sprite"),
			], 
			typeof(BigKarmaShrine), _Enums.BigKarmaShrine, _Enums.GameplayCategory);


		RegisterFullyManagedObjectType(
			[
				new Vector2Field("radius", Vector2.up * 134.5f, Vector2Field.VectorReprType.circle),
				new BooleanField("frame", true, displayName:"Use Frame"),
				new ColorField("topcolor", new Color(1f, 0.7f, 0.2f), displayName: "top color"),
				new ColorField("bottomcolor", new Color(0.6f, 0.46f, 0.14f), displayName: "bottom color"),
				new IntegerField("depth", 0, 30, 0, ManagedFieldWithPanel.ControlType.slider, "depth"),
				new IntegerField("spriteindex", 0, 9, 9, displayName: "karma display"),
				new StringField("spritename", "", "sprite name")
			], 
			typeof(BigKarmaShrine.MarkSprite), _Enums.KarmaShrineSprite, _Enums.GameplayCategory);
		RegisterEmptyObjectType<CustomWallMyceliaData, ManagedRepresentation>(_Enums.CustomWallMycelia, _Enums.DecorationsCategory);

		RegisterManagedObject<GuardProtectNode, GuardProtectData, GuardProtectRepresentation>(_Enums.GuardProtectNode, _Enums.GameplayCategory);

		RegisterFullyManagedObjectType(
		[
			new IntVector2Field("0zone", new(1, 1), IntVector2Field.IntVectorReprType.rect),
			new FloatField("1traction", 0f, 1f, 1f, displayName:"Traction", increment: 0.02f),
			new BooleanField("2slope", false, displayName:"slippery slopes"),
			new BooleanField("3tunnel", false, displayName:"no tunnel crawl")
		], 
		typeof(SlipperyZone), _Enums.SlipperyZone, _Enums.GameplayCategory);

		RegisterManagedObject<ColoredSSFuses, ColoredSSFusesData, ManagedRepresentation>(_Enums.ColoredSSFuses, _Enums.DecorationsCategory);
		RegisterEmptyObjectType<WaterMin, ManagedRepresentation>("WaterMin", _Enums.GameplayCategory.value);
	}

	internal static void Enable()
	{
		//TODO: make unapplies?
		try
		{
			foreach (var hk in __objectHooks) if (!hk.IsApplied) hk.Apply();
			On.PlacedObject.GenerateEmptyData += MakeEmptyData;
			On.DevInterface.ObjectsPage.CreateObjRep += CreateObjectReps;
			On.DevInterface.ObjectsPage.DevObjectGetCategoryFromPlacedType += ObjectsPageDevObjectGetCategoryFromPlacedType;
			On.Room.NowViewed += Room_Viewed;
			On.Room.NoLongerViewed += Room_NotViewed;
			CustomEntranceSymbols.Apply();
			ColoredLightBeam.Apply();
			NoWallSlideZones.Apply();
			RKAdditionalClimbables.Apply();
			//todo: check if it's okay to have like this
			_CommonHooks.PostRoomLoad += RoomPostLoad;
			//On.RainWorld.LoadResources += LoadLittlePlanetResources;
			ShortcutCannon.Apply();
			SlugcatEyeSelector.Apply();
			BigKarmaShrine.Apply();
			CustomWallMycelia.Apply();
			GuardProtectNode.Apply();
			SlipperyZone.ApplyHooks();
			WaterSpout.Apply();
			FanLightHooks.Apply();
			NoBatflyLurkZoneHooks.Apply();
			NoDropwigPerchZoneHooks.Apply();
			WaterFallDepthHooks.Apply();
			EvilDangleFruit.Apply();
			ColoredSSFuses.Apply();
			ColoredMudPit.Apply();
			GreenSparksDir.Implementation.Apply();

			_CompatHooks.Enable();
			WaterMin.Apply();

			LoadShaders();
		}
		catch (Exception e)
		{
			LogError(e);
		}

		DeprecatedItems.RegisterDeprecatedObject("PlacedWaterfall");
	}

	internal static void Disable()
	{
		//On.RainWorld.LoadResources -= LoadLittlePlanetResources;
		On.Room.NowViewed -= Room_Viewed;
		On.Room.NoLongerViewed -= Room_NotViewed;
		On.PlacedObject.GenerateEmptyData -= MakeEmptyData;
		On.DevInterface.ObjectsPage.CreateObjRep -= CreateObjectReps;
		On.DevInterface.ObjectsPage.DevObjectGetCategoryFromPlacedType -= ObjectsPageDevObjectGetCategoryFromPlacedType;
		_CommonHooks.PostRoomLoad -= RoomPostLoad;
		CustomEntranceSymbols.Undo();
		ColoredLightBeam.Undo();
		NoWallSlideZones.Undo();
		RKAdditionalClimbables.Undo();
		foreach (var hk in __objectHooks) if (hk.IsApplied) hk.Undo();
		ShortcutCannon.Undo();
		SlugcatEyeSelector.Undo();
		BigKarmaShrine.Undo();
		CustomWallMycelia.Undo();
		GuardProtectNode.Undo();
		SlipperyZone.Undo();
		WaterSpout.Undo();
		FanLightHooks.Undo();
		NoBatflyLurkZoneHooks.Undo();
		NoDropwigPerchZoneHooks.Undo();
		WaterFallDepthHooks.Undo();
		EvilDangleFruit.Undo();
		ColoredSSFuses.Undo();
		ColoredMudPit.Undo();
		GreenSparksDir.Implementation.Undo();
		WaterMin.Undo();
		_CompatHooks.Disable();
	}

	private static ObjectsPage.DevObjectCategories ObjectsPageDevObjectGetCategoryFromPlacedType(On.DevInterface.ObjectsPage.orig_DevObjectGetCategoryFromPlacedType orig, ObjectsPage self, PlacedObject.Type type)
	{
		ObjectsPage.DevObjectCategories res = orig(self, type);
		if (type == _Enums.ProjectedCircle
			|| type == _Enums.ColoredLightBeam
			|| type == _Enums.CustomEntranceSymbol
			|| type == _Enums.PWLightrod
			|| type == _Enums.UpsideDownWaterFall
			|| type == _Enums.LittlePlanet
			|| type == _Enums.FanLight
			|| type == _Enums.PCPlayerSensitiveLightSource
			|| type == _Enums.WaterFallDepth
			|| type == _Enums.BGFlatLight
			|| type == _Enums.AdvancedShader
			|| type == _Enums.BigWaterWheel
			|| type == _Enums.GreenSparksDir
			|| type == _Enums.ColoredLocalBlizzard
			)
			res = _Enums.DecorationsCategory;
		else if (type == _Enums.NoWallSlideZone
			|| type == _Enums.ClimbablePole
			|| type == _Enums.ClimbableWire
			|| type == EchoExtender._Enums.EEGhostSpot
			|| type == TheMast._Enums.PlacedWind
			|| type == TheMast._Enums.PlacedPearlChain
			|| type == _Enums.NoBatflyLurkZone
			|| type == _Enums.NoDropwigPerchZone
			|| type == _Enums.ColoredMudPit
			|| type == MoonStuff._Enums.BarbedWire
			)
			res = _Enums.GameplayCategory;
		else if (type == _Enums.EvilDangleFruit)
			res = ObjectsPage.DevObjectCategories.Consumable;
		else if (type == _Enums.ModFilter)
			res = _Enums.MiscObjectsCategory;

		return res;
	}

	private static void RoomPostLoad(Room self)
	{
		bool wormgrassDataFound = false;
		if (self.game == null)
		{
			return;
		}
		for (int m = 0; m < self.roomSettings.placedObjects.Count; m++)
		{
			if (!self.roomSettings.placedObjects[m].active)
			{
				continue;
			}
			PlacedObject pObj = self.roomSettings.placedObjects[m];
			switch (pObj.type.value)
			{
				case nameof(_Enums.LittlePlanet):
					self.AddObject(new LittlePlanet(self, pObj));
					break;
				case nameof(_Enums.NoWallSlideZone):
					self.AddObject(new NoWallSlideZone(self, pObj));
					break;
				case nameof(_Enums.ProjectedCircle):
					self.AddObject(new ProjectedCircleObject(self, pObj));
					break;
				case nameof(_Enums.UpsideDownWaterFall):
					self.AddObject(new UpsideDownWaterFallObject(self, pObj, 1f, 5f, 1f, 5f, 1f, "Water", true));
					break;
				case nameof(_Enums.ColoredLightBeam):
					var coloredLightBeam = new ColoredLightBeam(pObj);
					self.AddObject(coloredLightBeam);
					self.SetLightBeamBlink(coloredLightBeam, m);
					coloredLightBeam._baseColorMode = (pObj.data as ColoredLightBeam.ColoredLightBeamData)!.colorType is ColoredLightBeam.ColoredLightBeamData.ColorType.Environment;
					coloredLightBeam._effectColor = (int)(pObj.data as ColoredLightBeam.ColoredLightBeamData)!.colorType - 1;
					break;
				case nameof(_Enums.FanLight):
					self.AddObject(new FanLightObject(self, pObj, (pObj.data as FanLightData)!));
					break;
				case nameof(_Enums.ClimbablePole):
					self.AddObject(new ClimbablePole(self, (ClimbJumpVineData)pObj.data));
					break;
				case nameof(_Enums.ClimbableWire):
					MoreSlugcats.ClimbableVineRenderer? climbableVineRenderer = null;
					var num13 = self.updateList.Count - 1;
					while (num13 >= 0 && climbableVineRenderer == null)
					{
						if (self.updateList[num13] is MoreSlugcats.ClimbableVineRenderer r)
							climbableVineRenderer = r;
						num13--;
					}
					if (climbableVineRenderer == null)
					{
						climbableVineRenderer = new(self);
						self.AddObject(climbableVineRenderer);
					}
					self.waitToEnterAfterFullyLoaded = Math.Max(self.waitToEnterAfterFullyLoaded, 80);
					break;
				case nameof(_Enums.PCPlayerSensitiveLightSource):
					PlayerSensitiveLightSourceData data = (pObj.data as PlayerSensitiveLightSourceData)!;
					self.AddObject(new PlayerSensitiveLightSource(pObj, pObj.pos, data.Rad, data.DetectRad, data.minStrength, data.maxStrength, data.fadeSpeed, data.colorType.index - 2));
					break;
				case nameof(_Enums.WaterFallDepth):
					self.AddObject(new WaterFallDepth(self, pObj));
					break;
				case nameof(_Enums.BGFlatLight):
					self.AddObject(new BGFlatLight(pObj));
					break;
				case nameof(_Enums.AdvancedShader):
					self.AddObject(new AdvancedShader(pObj));
					break;
				case nameof(_Enums.BigWaterWheel):
					self.AddObject(new BigWaterWheel(pObj, self));
					break;
				case nameof(_Enums.ColoredMudPit):
					self.AddObject(new MudPit(pObj));
					break;
				case nameof(_Enums.GreenSparksDir):
					GreenSparksDir.AddOrRefresh(self);
					break;
				case nameof(_Enums.ColoredLocalBlizzard):
					self.AddObject(new ColoredLocalBlizzard(pObj, (pObj.data as ColoredLocalBlizzard.Data)!));
					break;
				case nameof(MoonStuff._Enums.BarbedWire):
					self.AddObject(new MoonStuff.BarbedWire(self, pObj));
					break;
			}
			if (pObj.data is WormgrassRectData && !wormgrassDataFound)
			{
				self.AddObject(new WormgrassManager(self));
				wormgrassDataFound = true;
			}
		}
	}

	private static void CreateObjectReps(On.DevInterface.ObjectsPage.orig_CreateObjRep orig, DevInterface.ObjectsPage self, PlacedObject.Type tp, PlacedObject pObj)
	{
		PlacedObjectRepresentation rep = null!;
		if (tp == _Enums.LittlePlanet)
		{
			CreateObjectIfNeeded();
			rep = new LittlePlanetRepresentation(self.owner, "LittlePlanet_Rep", self, pObj);
		}
		else if (tp == _Enums.NoWallSlideZone)
		{
			CreateObjectIfNeeded();
			rep = new FloatRectRepresentation(self.owner, $"{tp}_Rep", self, pObj, tp.ToString());
		}
		else if (tp == _Enums.CustomEntranceSymbol)
		{
			CreateObjectIfNeeded();
			rep = new CESRepresentation(self.owner, $"{tp}_Rep", self, pObj);
		}
		else if (tp == _Enums.UpsideDownWaterFall)
		{
			CreateObjectIfNeeded();
			rep = new UpDownWFRepresentation(self.owner, $"{tp}_Rep", self, pObj, tp.ToString());
		}
		else if (tp == _Enums.ColoredLightBeam)
		{
			CreateObjectIfNeeded();
			rep = new ColoredLightBeamRepresentation(self.owner, $"{tp}_Rep", self, pObj);
		}
		else if (tp == _Enums.ClimbablePole || tp == _Enums.ClimbableWire)
		{
			CreateObjectIfNeeded();
			rep = new ClimbJumpVineRepresentation(self.owner, $"{tp}_Rep", self, pObj);
		}
		else if (tp == _Enums.FanLight)
		{
			CreateObjectIfNeeded();
			rep = new FanLightRepresentation(self.owner, $"{tp}_Rep", self, pObj);
		}
		else if (tp == _Enums.NoBatflyLurkZone || tp == _Enums.NoDropwigPerchZone)
		{
			CreateObjectIfNeeded();
			rep = new ResizeableObjectRepresentation(self.owner, $"{tp}_Rep", self, pObj, tp.ToString(), true);
		}
		else if (tp == _Enums.PCPlayerSensitiveLightSource)
		{
			CreateObjectIfNeeded();
			rep = new PlayerSensitiveLightSourceRepresentation(self.owner, tp.ToString() + "_Rep", self, pObj, tp.ToString());
		}
		else if (tp == _Enums.WaterFallDepth)
		{
			CreateObjectIfNeeded();
			rep = new WaterFallDepthRepresentation(self.owner, tp.ToString() + "_Rep", self, pObj);
		}
		else if (tp == _Enums.EvilDangleFruit)
		{
			rep = new ConsumableRepresentation(self.owner, tp.ToString() + "_Rep", self, pObj, "Consumable: " + tp.ToString());
		}
		else if (tp == _Enums.BGFlatLight)
		{
			CreateObjectIfNeeded();
			rep = new BGFlatLightRepresentation(self.owner, tp.ToString() + "_Rep", self, pObj);
		}
		else if (tp == _Enums.AdvancedShader)
		{
			CreateObjectIfNeeded();
			rep = new AdvancedShaderRepresentation(self.owner, tp.ToString() + "_Rep", self, pObj);
		}
		else if (tp == _Enums.BigWaterWheel)
		{
			CreateObjectIfNeeded();
			rep = new BigWaterWheelRepresentation(self.owner, tp.ToString() + "_Rep", self, pObj, tp.ToString());
		}
		else if (tp == _Enums.ColoredMudPit)
		{
			CreateObjectIfNeeded();
			rep = new ColoredMudPit.ColoredMudPitRepresentation(self.owner, tp.ToString() + "_Rep", self, pObj, tp.ToString());
		}
		else if (tp == _Enums.GreenSparksDir)
		{
			CreateObjectIfNeeded();
			rep = new GreenSparksDir.Representation(self.owner, tp.ToString() + "_Rep", self, pObj, tp.ToString());
		}
		else if (tp == _Enums.ColoredLocalBlizzard)
		{
			CreateObjectIfNeeded();
			rep = new ColoredLocalBlizzard.Representation(self.owner, tp.ToString() + "_Rep", self, pObj, tp.ToString());
		}
		else if (tp == MoonStuff._Enums.BarbedWire)
		{
			CreateObjectIfNeeded();
			rep = new MoonStuff.BarbedWireRep(self.owner, tp.ToString() + "_Rep", self, pObj, tp.ToString());
		}
		else if (tp == _Enums.ModFilter)
		{
			CreateObjectIfNeeded();
			rep = new ModFilter.ModFilterRepresentation(self.owner, tp.ToString() + "_Rep", self, pObj, tp.ToString());
		}

		// Create object or call orig
		if (rep != null)
		{
			self.tempNodes.Add(rep);
			self.subNodes.Add(rep);
		}
		else
		{
			orig(self, tp, pObj);
		}

		// Returns true if the placed object was created, in case objects need to do something special like some base game cases.
		// Luckily I don't think any need to so far so it's kinda just useless to do so.
		bool CreateObjectIfNeeded()
		{
			if (pObj == null)
			{
				var camPos = self.owner.room.game.cameras[0].pos;
				pObj = new PlacedObject(tp, null)
				{
					// Prevent objects from accidentally going offscreen when you place them :steamhappy:
					pos = Custom.RestrictInRect(
						camPos + Vector2.Lerp(self.owner.mousePos, new Vector2(-683f, 384f), 0.25f) + Custom.DegToVec(UnityEngine.Random.value * 360f) * 0.2f,
						new FloatRect(camPos.x, camPos.y, camPos.x + 1366f, camPos.y + 768f))
				};
				self.RoomSettings.placedObjects.Add(pObj);
				return true;
			}
			return false;
		}
	}

	private static void MakeEmptyData(On.PlacedObject.orig_GenerateEmptyData orig, PlacedObject self)
	{
		if (self.type == _Enums.LittlePlanet)
		{
			self.data = new LittlePlanet.LittlePlanetData(self);
		}
		else if (self.type == _Enums.NoWallSlideZone)
		{
			self.data = new FloatRectData(self);
		}
		else if (self.type == _Enums.CustomEntranceSymbol)
		{
			self.data = new CESData(self);
		}
		else if (self.type == _Enums.UpsideDownWaterFall)
		{
			self.data = new UpDownWFData(self);
		}
		else if (self.type == _Enums.ColoredLightBeam)
		{
			self.data = new ColoredLightBeam.ColoredLightBeamData(self);
		}
		else if (self.type == _Enums.ClimbablePole)
		{
			self.data = new ClimbJumpVineData(self);
		}
		else if (self.type == _Enums.ClimbableWire)
		{
			self.data = new ClimbWireData(self);
		}
		else if (self.type == _Enums.FanLight)
		{
			self.data = new FanLightData(self);
		}
		else if (self.type == _Enums.NoBatflyLurkZone || self.type == _Enums.NoDropwigPerchZone)
		{
			self.data = new PlacedObject.ResizableObjectData(self);
		}
		else if (self.type == _Enums.PCPlayerSensitiveLightSource)
		{
			self.data = new PlayerSensitiveLightSourceData(self);
		}
		else if (self.type == _Enums.WaterFallDepth)
		{
			self.data = new WaterFallDepth.WaterFallDepthData(self);
		}
		else if (self.type == _Enums.EvilDangleFruit)
		{
			self.data = new PlacedObject.ConsumableObjectData(self);
		}
		else if (self.type == _Enums.BGFlatLight)
		{
			self.data = new BGFlatLight.Data(self);
		}
		else if (self.type == _Enums.AdvancedShader)
		{
			self.data = new AdvancedShader.Data(self);
		}
		else if (self.type == _Enums.BigWaterWheel)
		{
			self.data = new BigWaterWheel.Data(self);
		}
		else if (self.type == _Enums.ColoredMudPit)
		{
			self.data = new ColoredMudPit.ColoredMudPitData(self);
		}
		else if (self.type == _Enums.GreenSparksDir)
		{
			self.data = new GreenSparksDir.Data(self);
		}
		else if (self.type == _Enums.ColoredLocalBlizzard)
		{
			self.data = new ColoredLocalBlizzard.Data(self);
		}
		else if (self.type == MoonStuff._Enums.BarbedWire)
		{
			self.data = new MoonStuff.BarbedWireData(self);
		}
		else if (self.type == _Enums.ModFilter)
		{
			self.data = new ModFilter.ModFilterData(self);
		}

		orig(self);
	}

	internal delegate void Room_Void_None(Room instance);
	// internal static void Room_Loaded(Room_Void_None orig, Room instance)
	// {
	// 	orig(instance);
	// }
	internal static void Room_NotViewed(On.Room.orig_NoLongerViewed orig, Room instance)
	{
		orig(instance);
		foreach (var uad in instance.updateList) if (uad is INotifyWhenRoomIsViewed tar) tar.RoomNoLongerViewed();
	}
	internal static void Room_Viewed(On.Room.orig_NowViewed orig, Room instance)
	{
		orig(instance);
		foreach (var uad in instance.updateList) if (uad is INotifyWhenRoomIsViewed tar) tar.RoomViewed();
	}

	public static void LoadShaders()
	{
		AssetBundle bundle = AssetBundle.LoadFromFile(AssetManager.ResolveFilePath("assets/regionkit/rk_objects"));

		Custom.rainWorld.Shaders["LegacyColoredSprite2"] = FShader.CreateShader("LegacyColoredSprite2", bundle.LoadAsset<Shader>("Assets/Shaders/LegacyColoredSprite2.shader"));
		Custom.rainWorld.Shaders["ColorEffects"] = FShader.CreateShader("ColorEffects", bundle.LoadAsset<Shader>("Assets/Shaders/ColorEffects.shader"));

		Custom.rainWorld.Shaders["BGFlatLight"] = FShader.CreateShader("BGFlatLight", bundle.LoadAsset<Shader>("Assets/Shaders/BGFlatLight.shader"));
		Custom.rainWorld.Shaders["BGCloudLight"] = FShader.CreateShader("BGCloudLight", bundle.LoadAsset<Shader>("Assets/Shaders/BGFlatLight.shader"), ["cloudlight"]);
		Custom.rainWorld.Shaders["BGFlatLightAdditive"] = FShader.CreateShader("BGFlatLightAdditive", bundle.LoadAsset<Shader>("Assets/Shaders/BGFlatLightAdditive.shader"));
		Custom.rainWorld.Shaders["BGCloudLightAdditive"] = FShader.CreateShader("BGCloudLightAdditive", bundle.LoadAsset<Shader>("Assets/Shaders/BGFlatLightAdditive.shader"), ["cloudlight"]);

		Custom.rainWorld.Shaders["ASAxisHandleLine"] = FShader.CreateShader("ASAxisHandleLine", bundle.LoadAsset<Shader>("Assets/Shaders/ASAxisHandleLine.shader"));

		Custom.rainWorld.Shaders["WaterFallDepth"] = FShader.CreateShader("WaterFallDepth", bundle.LoadAsset<Shader>("Assets/Shaders/WaterFallDepth.shader"));
		Custom.rainWorld.Shaders["RKColoredLocalBlizzard"] = FShader.CreateShader("RKColoredLocalBlizzard", bundle.LoadAsset<Shader>("Assets/Shaders/RKColoredLocalBlizzard.shader"));
	}
}
