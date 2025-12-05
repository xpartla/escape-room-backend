namespace Game.Core.Models;

public class RoomModel
{
    public List<PositionModel> CharacterStartPositions { get; set; }
    public List<ExitModel> ExitPositions { get; set; }
    public List<WallModel> Walls { get; set; }
    public List<PositionModel> TaskPositions { get; set; }
    public List<ObstacleModel> ObstaclePositions { get; set; }
}
