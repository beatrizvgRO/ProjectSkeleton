namespace TheAdventure;
public class GameEngine{
    private const int maxSquars=14;
    private const double showInterval=1.4;
    private const double colorInterval=10.0;
    private const int squareSize=36;
    private const int height=60;
    private const int goodS=10;
    private const int badS=-15;
    private const double duration=0.35;
    private double showTimer;
    public void Update(GameState state,double deltaSeconds,bool left,bool right,bool up,bool down,int windowWidth,int windowHeight){
        if (state.Phase!=GamePhase.Playing) return;
        state.TimeRemaining-=deltaSeconds;
        if (state.TimeRemaining<=0){
            state.TimeRemaining=0;
            state.Phase=GamePhase.GameOver;
            return;
        }

        if (state.FlashTimer>0)
            state.FlashTimer-=deltaSeconds;
        state.NextColorChange-=deltaSeconds;
        if (state.NextColorChange<=0){
            state.PickRandomTarget();
            state.NextColorChange=colorInterval;
        }

        float dx=0f,dy=0f;
        if (left) dx-=1f;
        if (right) dx+=1f;
        if (up) dy-=1f;
        if (down) dy+=1f;
        if (dx != 0f && dy != 0f){
            dx*=0.7071f;
            dy*=0.7071f;
        }
        state.Player.Move(dx,dy,deltaSeconds,windowWidth,windowHeight);
        showTimer -= deltaSeconds;
        if (showTimer<=0 && state.Squares.Count<maxSquars){
            SpawnSquare(state,windowWidth,windowHeight);
            showTimer=showInterval;
        }

        var allColors=Enum.GetValues<SquareColor>();
        foreach (var sq in state.Squares.Where(s=>s.IsAlive)){
            if (!state.Player.Overlaps(sq.X,sq.Y,sq.Size)) continue;
            sq.IsAlive=false;
            if (sq.Color==state.TargetColor){
                state.Score+=goodS;
                state.LastCollectWasGood=true;
            }
            else{
                state.Score+=badS;
                state.LastCollectWasGood=false;
            }
            state.FlashTimer=duration;
            if(state.Score<0){
                state.Score=0;
                state.Phase=GamePhase.GameOver;
                return;
            }
        }state.Squares.RemoveAll(s=>!s.IsAlive);
    }

    private static void SpawnSquare(GameState state,int w,int h){
        var colors=Enum.GetValues<SquareColor>();
        SquareColor color = Random.Shared.NextDouble()<0.4
            ?state.TargetColor
            :colors[Random.Shared.Next(colors.Length)];
        int margin=squareSize+10;
        int x=Random.Shared.Next(margin,w-margin);
        int y=Random.Shared.Next(height+margin,h-margin);
        state.Squares.Add(new ColorSquare(x,y,color));
    }
}