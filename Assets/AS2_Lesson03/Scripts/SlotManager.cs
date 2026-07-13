using UnityEngine;
using UnityEngine.InputSystem;

//*** スロット管理クラス ***
public class SlotManager : MonoBehaviour
{
    private int[,] _slot;        // スロットの数字を格納する2次元配列
    private int _reelStopped;　　// スロットが停止した回数をカウントする変数
    private float[] _reelAngle;  // スロットの角度を格納する配列

    [Header("スロット設定")]
    public Transform[] _reels;


    void Start()
    {
        //一次元配列では一行のみの配列だが
        //二次元配列では行と列の配列になる
        _slot = new int[,]//スロットの初期化
        { //行数：5　列数：3
            {0,0,0 },
            {1,1,1 },
            {2,2,2 },
            {3,3,3 },
            {4,4,4 }
        }; // スロットの数字を格納する2次元配列

        _reelAngle = new float[] { _slot.GetLength(1) }; // スロットの角度を格納する配列
    }

    void Update()
    {
        PlayingSlot();

        if (Keyboard.current.spaceKey.wasPressedThisFrame
            || Mouse.current.leftButton.wasPressedThisFrame) // スペースキーまたはエンターキーが押されたとき
        {
            _reelStopped++;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _reelStopped = 0;
        }

        ratatereel();
    }

    //*** スロットのループ処理 ***
    //配列の中身を入れ替えてループさせる処理
    //引数：int　戻り値：なし
    public void ReelLoop(int reelIndex)
    {
        int length = _slot.GetLength(0);         // 配列の行数を取得
        int temp = _slot[length - 1, reelIndex]; // 最後の行の指定された列の要素を一時的に保存

        // (行数 - 1)をint型のyに代入し、yが0より大きい間ループを実行
        // yを1ずつ減少させながらループを実行
        for (int y = length - 1; y > 0; y--)
        {
            _slot[y, reelIndex] = _slot[y - 1, reelIndex]; // 1つ上の要素を下に代入
        }

        _slot[0, reelIndex] = temp; // 最初に保存した要素を代入
    }
    /*
    public void PlayingSlot()
    {
        int reelLength = _slot.GetLength(1); // 配列の列数を取得

        //xに0を代入し、xがreelLengthより小さい間ループを実行
        //xを1ずつ増加させながらループを実行

        for (int x = _reelStopped; x < reelLength; x++)
        {
            ReelLoop(x); // 各列に対してReelLoopを呼び出す
            _reelAngle[x] += 360 / _slot.GetLength(0); // スロットの角度を更新
        }
    }
    */

    private void ratatereel()
    {
        for (int x = 0; x < _slot.GetLength(1); x++)
        {
            _reels[x].eulerAngles = Vector3.right * _reelAngle[x]; // スロットの角度を適用
        }
    }

    private bool GetHitReel()//7月27日まで　これはあくまでヒントなので別のメソッドでもいい
    {
        bool hit = false;

        // ヒット判定

        return hit;
    }
}
