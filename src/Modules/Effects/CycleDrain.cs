using EffExt;
using Random = UnityEngine.Random;

namespace RegionKit.Modules.Effects
{
	public class CycleDrain : UpdatableAndDeletable {
		internal static void __RegisterBuilder() {
			new EffectDefinitionBuilder("CycleDrain")
				.SetUADFactory(UADFactory)
				.SetCategory(_Enums.RegionKit_Gameplay.value)
				.Register();
			// the effect relies on this object to work, hope it's fine to register it here
			RegisterEmptyObjectType<CycleDrainMax, ManagedRepresentation>("CycleDrainMax", _Enums.RegionKit_Gameplay.value);
		}
		public static UpdatableAndDeletable UADFactory(Room _room, EffectExtraData _data, bool firstTimeRealized) {
			return new CycleDrain(_room, _data);
		}
		public class CycleDrainMax(PlacedObject owner) : ManagedData(owner, null);
		private EffectExtraData data;
		public CycleDrain(Room room, EffectExtraData data) {
			this.data = data;
			endLevel = room.waterObject.originalWaterLevel;
			var limits = (from x in room.roomSettings.placedObjects where x.type.value == nameof(CycleDrainMax) select x).ToArray();
			startLevel = limits.Length == 0 ? endLevel : limits[Random.Range(0, limits.Length)].pos.y;
		}
		public float startLevel;
		public float endLevel;
        
		public override void Update(bool eu) {
			if (room?.waterObject is null) return;
			room.waterObject.originalWaterLevel = Mathf.Lerp(startLevel, endLevel, room.world.rainCycle.CycleProgression);
		}
	}
}
