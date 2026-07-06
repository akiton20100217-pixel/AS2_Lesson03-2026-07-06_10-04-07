using UnityEngine;

//*** スロット管理クラス ***
public class SlotManager : MonoBehaviour
{
    private int[,] _slot;

    void Start()
    {
        //一次元配列では一行のみの配列だが
        //二次元配列では行と列の配列になる
        _slot = new int[,]//スロットの初期化
        {
            {0,0,0 },
            {1,1,1 },
            {2,2,2 },
            {3,3,3 },
            {4,4,4 }
        }; // スロットの数字を格納する2次元配列
    }

    void Update()
    {
        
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

        Debug.Log($"_slot[0, {reelIndex}] = {_slot[0, reelIndex]}");
    }

    public void PlayingSlot()
    {
        int reelLength = _slot.GetLength(1); // 配列の列数を取得

        //xに0を代入し、xがreelLengthより小さい間ループを実行
        //xを1ずつ増加させながらループを実行
        for (int x = 0; x < reelLength; x++)
        {
            ReelLoop(x); // 各列に対してReelLoopを呼び出す
        }
    }
}
