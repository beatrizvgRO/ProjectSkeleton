using System.Diagnostics;
using Silk.NET.SDL;
namespace TheAdventure;

public static class Program{
        private const int WinW = 800;private const int WinH = 800;
    public static void Main(){
        var sdl=new Sdl(new SdlContext());
        var sdlInitialResult=sdl.Init(Sdl.InitVideo|Sdl.InitAudio|Sdl.InitEvents|Sdl.InitTimer);
        if (sdlInitialResult<0)
            throw new InvalidOperationException("Failed to initialize SDL.");

        IntPtr window;
        unsafe{

            window = (IntPtr)sdl.CreateWindow(
                "Color Challenge - 60 seconds to win!",
                Sdl.WindowposUndefined,Sdl.WindowposUndefined,
                WinW, WinH,
                (uint)WindowFlags.Resizable|(uint)WindowFlags.AllowHighdpi);
            if (window == IntPtr.Zero)
                throw sdl.GetErrorAsException()??new Exception("Failed to create window.");
        }

        IntPtr renderer;
        unsafe{
            renderer=(IntPtr)sdl.CreateRenderer((Window*)window,-1,
                (uint)RendererFlags.Accelerated);
            if (renderer!=IntPtr.Zero)
                sdl.RenderSetVSync((Renderer*)renderer, 1);
        }

        if (renderer==IntPtr.Zero)
            throw sdl.GetErrorAsException()??new Exception("Failed to create renderer.");
        ReadOnlySpan<byte> keys;
        unsafe { keys = new(sdl.GetKeyboardState(null), (int)KeyCode.Count);}

        var evenT= new Event();
        var time= new Stopwatch();
        var state= new GameState();
        var engine= new GameEngine();
        using var scoresCount= new ScoreManager();
        bool quit= false;
        time.Start();

        while (!quit){
            while (sdl.PollEvent(ref evenT)!=0){
                switch(evenT.Type){
                    case (uint)EventType.Quit:
                        quit = true;
                        break;
                    case (uint)EventType.Keydown:
                        HandleKeyDown((KeyCode)evenT.Key.Keysym.Scancode,state,scoresCount);
                        break;
                }
            }

            var delta= time.Elapsed.TotalSeconds;
            time.Restart();
            if (state.Phase == GamePhase.Playing){

                bool left= keys[(byte)KeyCode.Left]>0 || keys[(byte)KeyCode.A]>0;
                bool right= keys[(byte)KeyCode.Right]>0 || keys[(byte)KeyCode.D]>0;
                bool up= keys[(byte)KeyCode.Up]>0 || keys[(byte)KeyCode.W]>0;
                bool down= keys[(byte)KeyCode.Down]>0 || keys[(byte)KeyCode.S]>0;
                engine.Update(state,delta,left,right,up,down,WinW,WinH);

                if (state.Phase==GamePhase.GameOver)//cuando se dan las condiciones de finalizar
                    state.IsNewHighScore=scoresCount.TryUpdateHighScore(state.Score);//updatear high score
            }
            unsafe{Render(sdl,(Renderer*)renderer,state,scoresCount.highScore);}
        }
        unsafe {sdl.DestroyWindow((Window*)window);}
        sdl.Quit();
    }


    private static unsafe void Render(Sdl sdl,Renderer* r,GameState state,int highScore){
        switch (state.Phase){
            case GamePhase.Menu:RenderMenu(sdl,r,highScore);break;
            case GamePhase.Playing:RenderGame(sdl,r,state);break;
            case GamePhase.GameOver:RenderGameOver(sdl,r,state,highScore);break;
        }sdl.RenderPresent(r);
    }

    private static void HandleKeyDown(KeyCode key,GameState state,ScoreManager scores){

        switch (state.Phase){
            case GamePhase.Menu when key==KeyCode.Return || key==KeyCode.Space://?
                state.Reset(WinW,WinH);
                break;
            case GamePhase.GameOver when key==KeyCode.Return || key==KeyCode.Space:
                state.Reset(WinW, WinH);
                break;
            case GamePhase.Playing when key==KeyCode.Escape:
                state.Phase=GamePhase.GameOver;
                state.IsNewHighScore = scores.TryUpdateHighScore(state.Score);
                break;
        }
    }

    private static unsafe void RenderMenu(Sdl sdl,Renderer* r,int highScore)//primera pantalla
    {
        sdl.SetRenderDrawColor(r,18,18,30,255);
        sdl.RenderClear(r);
        DrawBackground(sdl, r);

        SdlDraw.DrawText(sdl,r,"COLOR CHALLENGE",200,180,8,255,230,50);
        SdlDraw.DrawText(sdl,r,"60 SECOND CHALLENGE",120,380,3,200,200,220);
        SdlDraw.DrawText(sdl,r,"You can move with W A S D or arrows",100,460,3,160,160,180);
        SdlDraw.DrawText(sdl,r,"collect only the correct color it changes",95,510,3,160,160,180);
        SdlDraw.DrawText(sdl,r,"wrong color -15 right color +10",85,555,3,160,160,180);
        SdlDraw.DrawText(sdl,r,"If you lose all the points you fail",100,600,3,160,160,180);
        if (highScore > 0){
            SdlDraw.DrawText(sdl,r,$"BEST{highScore}",250,660,4,255,215,0);
        }
        SdlDraw.DrawText(sdl,r,"pres space to start playing",140,720,3,100,220,255);
    }
    
    private static unsafe void RenderGame(Sdl sdl,Renderer* r,GameState state){   
        sdl.SetRenderDrawColor(r,18,18,30,255);
        sdl.RenderClear(r);
        DrawBackground(sdl,r);
        if (state.FlashTimer>0){
            byte alpha = (byte)(Math.Min(state.FlashTimer/0.35,1.0)*80);//to chnage
            if (state.LastCollectWasGood)
                SdlDraw.FillRect(sdl,r,0,60,WinW,WinH-60,60,220,80,alpha);
            else
                SdlDraw.FillRect(sdl,r,0,60,WinW,WinH-60,220,50,50,alpha);
        }

        var p = state.Player;
        SdlDraw.FillCircle(sdl,r,p.X + 3,p.Y + 3,p.radius,0,0,0,100);
        SdlDraw.FillCircle(sdl,r,p.X,p.Y,p.radius,20,20,20);
        SdlDraw.FillCircle(sdl,r,p.X,p.Y, p.radius-2,60,60,70);
        SdlDraw.FillCircle(sdl,r,p.X,p.Y,p.radius-6,30,30,36);

        foreach (var sq in state.Squares){
            var rgb=ColorSquare.ToRgb(sq.Color);
            SdlDraw.FillRect(sdl, r, sq.X, sq.Y, sq.Size, sq.Size, rgb.R, rgb.G, rgb.B);
            SdlDraw.DrawRect(sdl, r, sq.X, sq.Y, sq.Size, sq.Size,255,255,255,60);
        }
        RenderHud(sdl,r,state);
    }

    private static unsafe void RenderHud(Sdl sdl, Renderer* r, GameState state){
        SdlDraw.FillRect(sdl,r,0,0,WinW,58,10,10,20);
        sdl.SetRenderDrawColor(r,60,60,90,255);
        sdl.RenderDrawLine(r,0,58,WinW,58);
        SdlDraw.DrawText(sdl,r,"SCORE",12,8,3,120,120,160);
        SdlDraw.DrawText(sdl,r,state.Score.ToString(),12,32,4,255,255,255);

        int seg=(int)Math.Ceiling(state.TimeRemaining);
        byte tr=seg<=10 ? (byte)220 : (byte)255;
        byte tg=seg<=10 ? (byte)60  : (byte)255;
        byte tb=seg<=10 ? (byte)60  : (byte)255;

        SdlDraw.DrawText(sdl,r,"TIME",330,8,3,120,120,160);
        SdlDraw.DrawText(sdl,r,$"{seg:D2}",330,32,4,tr,tg,tb);
        SdlDraw.DrawText(sdl, r,"COLLECT",450,8,3,120,120,160);
        var targRgb=ColorSquare.ToRgb(state.TargetColor);
        string targName=ColorSquare.Name(state.TargetColor);
        SdlDraw.FillRect(sdl,r,450,30,22,22,targRgb.R,targRgb.G,targRgb.B);
        SdlDraw.DrawRect(sdl,r,450,30,22,22,255,255,255,120);
        SdlDraw.DrawText(sdl,r,targName,480,32,4,targRgb.R,targRgb.G,targRgb.B);
        double fraction = Math.Clamp(state.NextColorChange/10.0,0,1);
        int barW = (int)(300 * fraction);
        SdlDraw.FillRect(sdl,r,450,56,300,3,80,80,100);
        SdlDraw.FillRect(sdl,r,450,56,barW,3,targRgb.R,targRgb.G,targRgb.B);
    }
    private static unsafe void RenderGameOver(Sdl sdl,Renderer* r,GameState state,int highScore){
        sdl.SetRenderDrawColor(r,12,8,18,255);
        sdl.RenderClear(r);
        DrawBackground(sdl,r);
        SdlDraw.DrawText(sdl,r,"GAMEOVER",185,200,7,220,50,50);
        SdlDraw.DrawText(sdl,r,"SCORE",290,340,4,140,140,170);
        SdlDraw.DrawText(sdl,r,state.Score.ToString(),290,380,6,255,255,255);
        SdlDraw.DrawText(sdl,r,"BEST",300,480,4,200,170,0);
        SdlDraw.DrawText(sdl,r,highScore.ToString(),300,520,6,255,215,0);

        if (state.IsNewHighScore)
            SdlDraw.DrawText(sdl,r,"NEW HIGH SCORE",185,600,4,60,220,120);
        SdlDraw.DrawText(sdl, r, "PRESS SPACE TO PLAY AGUEN",135,690,3,100,200,255);
    }
    private static unsafe void DrawBackground(Sdl sdl,Renderer* r){
        sdl.SetRenderDrawColor(r,28,28,45,255);
        for (int x=0;x<WinW;x+=40)
            sdl.RenderDrawLine(r,x,60,x,WinH);
        for (int y=60; y<WinH; y+=40)
            sdl.RenderDrawLine(r,0,y,WinW,y);
    }
}