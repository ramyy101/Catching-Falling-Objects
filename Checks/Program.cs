using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

// Only the Unity calls needed for these isolated game rule checks.
namespace UnityEngine {
    public class MonoBehaviour {
        public object gameObject = new();
        public Transform transform = new();
        protected void Destroy(object obj) {}
    }
    public class Transform { public (float x,float y,float z) position; }
    public class SerializeField : Attribute {}
    public static class Time { public static float timeScale = 1; }
    public static class Mathf { public static int Max(int a,int b) => Math.Max(a,b); }
    public static class Debug { public static void Log(string value) {} }
}
namespace UnityEngine.SceneManagement {
    public static class SceneManager {
        public static int scene = -1;
        public static void LoadScene(int index) => scene=index;
    }
}
namespace TMPro { public class TMP_Text { public string text; } }

class Checks {
    static void Call(object obj,string method) =>
        obj.GetType().GetMethod(method, BindingFlags.Instance|BindingFlags.NonPublic).Invoke(obj,null);
    static void Check(bool ok,string name) {
        if (!ok) throw new Exception(name);
        Console.WriteLine("PASS " + name);
    }
    static GameManager Start() {
        GameManager.instance=null;
        var g=new GameManager { scoreText=new TMPro.TMP_Text() };
        Call(g,"Awake");
        Call(g,"Start");
        return g;
    }
    static void Main() {
        var g=Start();
        Check(g.scoreText.text=="Score: 0","initial display");
        g.BallCaught();
        Check(g.score==1 && GameManager.savedScore==1 && g.scoreText.text=="Score: 1","catch");
        new pause().PauseGame();
        Check(Time.timeScale==0 && SceneManager.scene==2,"pause");
        new resume().ResumeGame();
        g=Start();
        Check(g.score==1 && SceneManager.scene==0 && Time.timeScale==1,"resume score");
        var ball=new DestroyBelow();
        ball.transform.position=(0,-5,0);
        Call(ball,"Update");
        ball.transform.position=(0,-6,0);
        Call(ball,"Update");
        Call(ball,"Update");
        for(int i=0;i<6;i++) g.BallMissed();
        Check(SceneManager.scene==0,"one miss per falling object");
        g.BallCaught();
        g.BallMissed();
        Check(SceneManager.scene==0,"catch cancels a miss");
        g.BallMissed();
        Check(SceneManager.scene==3 && Time.timeScale==0 && g.score==0 && GameManager.savedScore==0,"game over at eight");
        new res().restartGame();
        g=Start();
        Check(g.score==0 && Time.timeScale==1 && SceneManager.scene==0,"restart");
        g.BallCaught();
        new exitt().ExitGame();
        Check(SceneManager.scene==1 && GameManager.savedScore==0,"exit");
        new MainMenu().PlayGame();
        Check(SceneManager.scene==0,"play");
        g=Start();
        g.BallCaught();
        for(int i=0;i<8;i++) g.BallMissed();
        Check(SceneManager.scene==3,"miss count never negative");
    }
}
