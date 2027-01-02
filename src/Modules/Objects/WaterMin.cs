namespace RegionKit.Modules.Objects
{
	public class WaterMin(PlacedObject pobj) : ManagedData(pobj, null) {
		[IntVector2Field("Width", 4, 1, IntVector2Field.IntVectorReprType.rect)]
		internal IntVector2 Width;
		public static void Apply()
		{
			On.Room.ModifyTileWaterLevels += On_Room_ModifyTileWaterLevels;
			On.Water.DefaultSurface.TargetWaterLevel += On_DefaultSurface_TargetWaterLevel;
		}
		public static void Undo()
		{
			On.Room.ModifyTileWaterLevels -= On_Room_ModifyTileWaterLevels;
			On.Water.DefaultSurface.TargetWaterLevel -= On_DefaultSurface_TargetWaterLevel;
		}
		private static float On_DefaultSurface_TargetWaterLevel(On.Water.DefaultSurface.orig_TargetWaterLevel orig, Water.DefaultSurface self, float horizontalPosition) {
			float o = orig(self, horizontalPosition);
			foreach (var pobj in self.water.room.roomSettings.placedObjects.Where(x => x.type.value == nameof(WaterMin))) {
				var data = (WaterMin)pobj.data;
				var rect = (pobj.pos + data.Width.ToVector2()*20);
				float lb = Mathf.Min(pobj.pos.x, rect.x);
				float rb = Mathf.Max(pobj.pos.x, rect.x);
				if (horizontalPosition > lb && horizontalPosition < rb) {
					o = Mathf.Max(o, rect.y - self.water.room.roomSettings.WaveAmplitude - 5f);
				}
			}
			return o;
		}
		private static void On_Room_ModifyTileWaterLevels(On.Room.orig_ModifyTileWaterLevels orig, Room self) {
			orig(self);
			foreach (var pobj in self.roomSettings.placedObjects.Where(x => x.type.value == nameof(WaterMin))) {
				var data = (WaterMin)pobj.data;
				var intpos = self.GetTilePosition(pobj.pos);
				int y = (intpos + data.Width).y;
				int lb = Mathf.Max(0, intpos.x);
				int rb = Mathf.Min(self.TileWidth - 1, (intpos + data.Width).x);
				for (int i = lb; i <= rb; i++) {
					for (int j = 0; j <= y; j++) {
						if (self.Tiles[i, j].AnyWater) self.Tiles[i, j].waterInt = j == y ? 2 : 1;
					}
				}
			}
		}
	}
}
