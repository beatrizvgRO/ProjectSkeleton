using System.Text.Json;
namespace TheAdventure;

public class ScoreManager : IDisposable{
    private static readonly string SavePath=Path.Combine(AppContext.BaseDirectory,"highscore.json");
    public int highScore {get;private set;}
    private bool disposal;
    public ScoreManager(){
        highScore=Load();
    }
    public bool TryUpdateHighScore(int score){
        if (score>highScore){
            highScore=score;
            Save();
            return true;
        }
        return false;
    }
    private sealed record SaveData{public int HighScore {get;init;}}
    private void Save(){
        try{
            var json=JsonSerializer.Serialize(new SaveData {HighScore=highScore});
            File.WriteAllText(SavePath,json);
        }
        catch {}//?
    }
     private int Load(){
        try{
            if (!File.Exists(SavePath)) return 0;
            var json=File.ReadAllText(SavePath);
            var data=JsonSerializer.Deserialize<SaveData>(json);
            return data?.HighScore??0;
        }
        catch{return 0;}
    }
    public void Dispose(){
        if (!disposal){
            disposal=true;
            GC.SuppressFinalize(this);
        }
    }

}