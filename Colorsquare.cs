
namespace TheAdventure;

public enum SquareColor{Red,Blue,Green,Yellow,Purple}
public record struct RgbColor(byte R,byte G,byte B);

public class ColorSquare
{
    public int X{get;set;}
    public int Y{get;set;}
    public int Size{get;}=36;
    public SquareColor Color{get;}
    public bool IsAlive {get;set;}=true;

    public ColorSquare(int x,int y,SquareColor color){
        X=x;
        Y=y;
        Color=color;
    }

    public static RgbColor ToRgb(SquareColor color)=>color switch{
        SquareColor.Red=> new RgbColor(220,50,50),
        SquareColor.Blue=> new RgbColor(50,120,220),
        SquareColor.Green => new RgbColor(60,200,80),
        SquareColor.Yellow=> new RgbColor(240,210,40),
        SquareColor.Purple=> new RgbColor(180,60,220),
        _               => new RgbColor(200,200,200)
    };

    public static string Name(SquareColor color)=> color switch{
        SquareColor.Red=>"RED",
        SquareColor.Blue=>"BLUE",
        SquareColor.Green=>"GREEN",
        SquareColor.Yellow=>"YELLOW",
        SquareColor.Purple=>"PURPLE",
        _               =>"???"
    };
}