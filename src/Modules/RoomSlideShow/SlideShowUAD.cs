namespace RegionKit.Modules.RoomSlideShow;

public class SlideShowUAD : UpdatableAndDeletable, IDrawable
{
	//private readonly Room room;
	private readonly PlacedObject _owner;
	private readonly Playback _playback = null!;
	private PlayState _playState = null!;
	private SlideShowInstant _prevInstant;
	private SlideShowInstant _thisInstant;
	private ManagedData _Data => (ManagedData)_owner.data;

	public SlideShowUAD(
		Room room,
		PlacedObject placedObject)
	{
		this.room = room;
		this._owner = placedObject;
		try
		{
			(Playback? playback, _) = _Module.__playbacksById[_Data.GetValue<string>("00id") ?? "test"];
			this._playback = playback;
			this._playState = new(playback);
		}
		catch (Exception ex)
		{
			LogError($"Error constructing slideshow UAD {ex} destroying itself");
			Destroy();
		}
		_prevInstant = _thisInstant = new SlideShowInstant(
			"Circle20",
			"Basic",
			ContainerCodes.Foreground,
			Vector2.zero,
			Color.white,
			new(1f, 1f),
			0f);
	}
	public override void Update(bool eu)
	{
		try
		{
			base.Update(eu);
			if (!_playState.Completed)
			{
				_playState.Update();
			}
			_prevInstant = _thisInstant;
			_thisInstant = _playState.ThisInstant();
		}
		catch (Exception ex)
		{
			LogError($"Error on slideshow uad update {ex}, deleting itself");
			Destroy();
		}
	}
	public void AddToContainer(
		RoomCamera.SpriteLeaser sLeaser,
		RoomCamera rCam,
		FContainer? newContatiner)
	{
		//newContatiner ??= rCam.ReturnFContainer(_Data.container.ToString());
		var useContainer = _thisInstant.container;
		if (_thisInstant.shader == "AlphaLevelColor")
		{
			useContainer = (ContainerCodes)Math.Max((int)_thisInstant.container, (int)ContainerCodes.Foreground);
		}
		newContatiner ??= rCam.ReturnFContainer(useContainer.ToString());
		foreach (FSprite fsprite in sLeaser.sprites)
		{
			fsprite.RemoveFromContainer();
			newContatiner.AddChild(fsprite);
		}
	}
	public void ApplyPalette(
		RoomCamera.SpriteLeaser sLeaser,
		RoomCamera rCam,
		RoomPalette palette)
	{

	}
	public void DrawSprites(
		RoomCamera.SpriteLeaser sLeaser,
		RoomCamera rCam,
		float timeStacker,
		Vector2 camPos)
	{
		FAtlasElement element = Futile.atlasManager.GetElementWithName(Futile.atlasManager.DoesContainElementWithName(_thisInstant.elementName) ? _thisInstant.elementName : "Futile_White");
		FShader shader = rCam.game.rainWorld.Shaders.TryGetValue(_thisInstant.shader, out FShader selectedShader) ? selectedShader : rCam.game.rainWorld.Shaders["Basic"];
		Vector2 positionShift = Vector2.Lerp(_prevInstant.position, _thisInstant.position, timeStacker);
		Color color = Color.Lerp(_prevInstant.color, _thisInstant.color, timeStacker);
		Vector2 scale = Vector2.Lerp(_prevInstant.scale, _thisInstant.scale, timeStacker);
		float rotation = Mathf.LerpAngle(_prevInstant.rotationDegrees, _thisInstant.rotationDegrees, timeStacker);
		FSprite mainSprite = sLeaser.sprites[0];
		mainSprite.element = element;
		mainSprite.shader = shader;
		mainSprite.color = color;
		switch (_Data)
		{
		case SlideShowMeshData meshData:
			TriangleMesh mesh = (TriangleMesh)mainSprite;
			// FSprite centroidMarker = sLeaser.sprites[1];
			//todo: add rotation and scale?
			mesh.MoveVertice(0, _owner.pos + positionShift - camPos);
			mesh.MoveVertice(1, _owner.pos + positionShift + meshData.quad[1] - camPos);
			mesh.MoveVertice(2, _owner.pos + positionShift + meshData.quad[3] - camPos);
			mesh.MoveVertice(3, _owner.pos + positionShift + meshData.quad[2] - camPos);

			// for (int i = 0; i < 4; i++)
			// {
			// 	mesh.verticeColors[i] = color;
			// }
			mesh.UVvertices[0] = element.uvBottomLeft;
			mesh.UVvertices[1] = element.uvBottomRight;
			mesh.UVvertices[3] = element.uvTopRight;
			mesh.UVvertices[2] = element.uvTopLeft;
			break;
		case SlideShowRectData rectData:
			//FSprite sprite = sLeaser.sprites[0];
			mainSprite.SetPosition(_owner.pos + rectData.p2 / 2f + positionShift - camPos);
			mainSprite.width = rectData.p2.x * scale.x;
			mainSprite.height = rectData.p2.y * scale.y;
			mainSprite.rotation = rotation;
			break;
		default:
			LogError($"Invalid managedData in SlideShowUAD: {_Data.GetType()}");
			this.Destroy();
			return;
		}
		if (!sLeaser.deleteMeNextFrame && (base.slatedForDeletetion || this.room != rCam.room))
		{
			sLeaser.CleanSpritesAndRemove();
		}
		if (_thisInstant.container != _prevInstant.container)
		{
			AddToContainer(sLeaser, rCam, null);
		}
	}
	public void InitiateSprites(
		RoomCamera.SpriteLeaser sLeaser,
		RoomCamera rCam)
	{
		ref FSprite[]? sprites = ref sLeaser.sprites;
		sprites = new FSprite[1];
		TriangleMesh.Triangle[]? tris = new TriangleMesh.Triangle[]
		{
			new TriangleMesh.Triangle(0, 1, 2),
			new TriangleMesh.Triangle(2, 1, 3)
		};
		//TriangleMesh? mesh = new TriangleMesh("Futile_White", tris, true);
		sprites[0] = _Data switch
		{
			SlideShowMeshData meshData => new TriangleMesh("Futile_White", tris, false),
			SlideShowRectData rectData => new FSprite("Futile_White", true)
			{
				// anchorX = 0f,
				// anchorY = 0f
			},
			_ => throw new ArgumentException($"Illegal ManagedData {_Data} ({_Data.GetType().FullName}) in slideshow UAD!")
		};
		// sprites[1] = new FSprite("Circle20");
		//LogWarning($"{_thisInstant}, {_prevInstant}");
		AddToContainer(
			sLeaser,
			rCam,
			null
			);
	}
}
