namespace TheAdventure;

public class Player{
    public int X{get;set;}
    public int Y{get;set;}
    public int radius{get;}=18;
    public float speed {get;}=220f;
    public Player(int startX,int startY){
        X = startX;
        Y = startY;
    }
    public void Move(float dx,float dy,double deltaSeconds,int windowWidth,int windowHeight){
        X+=(int)(dx*speed*deltaSeconds);
        Y+=(int)(dy*speed*deltaSeconds);
        X =Math.Clamp(X,radius,windowWidth-radius);
        Y =Math.Clamp(Y,radius+60,windowHeight-radius);
    }
    public bool Overlaps(int sx,int sy,int size){
        int closestX=Math.Clamp(X,sx,sx+size);
        int closestY=Math.Clamp(Y,sy,sy+size);
        int dx=X-closestX;
        int dy=Y-closestY;
        return (dx*dx+dy*dy)<(radius*radius);
    }
}