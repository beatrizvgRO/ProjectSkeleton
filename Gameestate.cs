namespace TheAdventure;
public enum GamePhase{
     Menu,Playing,GameOver
}

public class GameState{
    public GamePhase Phase {get;set;}=GamePhase.Menu;
    public int Score {get;set;}
    public double TimeRemaining {get;set;}=60.0;
    public SquareColor TargetColor {get;set;}=SquareColor.Red;
    public double NextColorChange {get;set;}=10.0;
    public List<ColorSquare> Squares {get;}=new();
    public Player Player {get;}=new(400,400);
    public bool IsNewHighScore {get;set;}
    public double FlashTimer {get;set;}
    public bool LastCollectWasGood {get;set;}
    public void Reset(int windowWidth,int windowHeight){
        Phase=GamePhase.Playing;
        Score=0;
        TimeRemaining=60.0;
        NextColorChange=10.0;
        Squares.Clear();
        IsNewHighScore=false;
        FlashTimer=0;
        Player.X=windowWidth/2;
        Player.Y=windowHeight/2;
        PickRandomTarget();
    }
    public void PickRandomTarget(){
        var values=Enum.GetValues<SquareColor>();
        SquareColor next;
        do{next=values[Random.Shared.Next(values.Length)];}
        while(next==TargetColor && values.Length>1);
        TargetColor=next;
    }
}