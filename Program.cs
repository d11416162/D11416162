// 宣告 Enum 型別
enum Color { Red, Green, Blue }

// 進入點
class Program
{
    static void Main()
    {
        // 1. 宣告整數變數
        int a = 10;
        // 2. 宣告浮點數變數
        float b = 3.14f;
        // 3. 宣告雙精度浮點數
        double c = 2.71828;
        // 4. 宣告字元變數
        char d = 'A';
        // 5. 宣告字串變數
        string e = "Hello";
        // 6. 宣告布林變數
        bool f = true;
        // 7. 變數名稱區分大小寫
        int G = 5;
        int g = 6;
        // 8. 變數必須先宣告才能使用
        int h;
        h = 20;
        // 9. 變數可以重新賦值
        h = 30;
        // 10. 常數宣告 (不可再更改)
        const int i = 100;
        // 11. byte 型別 (0~255)
        byte j = 255;
        // 12. short 型別 (-32768~32767)
        short k = -32000;
        // 13. long 型別 (很大的整數)
        long l = 123456789012345;
        // 14. decimal 型別 (高精度小數)
        decimal m = 1.23456789m;
        // 15. 變數可用 var 自動推斷型別
        var n = "自動推斷字串";
        // 16. 變數可用 var 推斷整數
        var o = 42;
        // 17. 變數可用 var 推斷浮點數
        var p = 3.14;
        // 18. 變數可用 var 推斷布林
        var q = false;
        // 19. 變數可用 var 推斷字元
        var r = 'Z';
        // 20. 變數可用 var 推斷 decimal
        var s = 9.99m;
        // 21. 變數可用 var 推斷 long
        var t = 123456789L;
        // 22. 變數可用 var 推斷 double
        var u = 1.23d;
        // 23. 變數可用 var 推斷 float
        var v = 1.23f;
        // 24. 變數可用 var 推斷 short
        var w1 = (short)123;
        // 25. 變數可用 var 推斷 byte
        var x1 = (byte)12;
        // 26. 變數可用 var 推斷 uint
        var y1 = 123u;
        // 27. 變數可用 var 推斷 ulong
        var z1 = 123UL;
        // 28. 變數可用 var 推斷 sbyte
        var aa1 = (sbyte)-10;
        // 29. 變數可用 var 推斷 ushort
        var ab1 = (ushort)65535;
        // 30. 變數可用 var 推斷 char
        var ac1 = 'C';
        // 31. 變數可用 var 推斷 string
        var ad1 = "資管系";
        // 32. 變數可用 var 推斷 bool
        var ae1 = true;
        // 33. 變數可用 var 推斷 object
        object af1 = "物件型別";
        // 34. 變數可用 var 推斷 null (需明確型別)
        string ag1 = null;
        // 35. 變數可用 var 推斷陣列
        var ah1 = new int[] { 1, 2, 3 };
        // 36. 變數可用 var 推斷 List
        var ai1 = new System.Collections.Generic.List<int>();
        // 37. 變數可用 var 推斷 Dictionary
        var aj1 = new System.Collections.Generic.Dictionary<string, int>();
        // 38. 變數可用 var 推斷 Tuple
        var ak1 = (1, "tuple");
        // 39. 變數可用 var 推斷匿名型別
        var al1 = new { Name = "Tom", Age = 20 };
        // 40. 變數可用 var 推斷 DateTime
        var am1 = System.DateTime.Now;
        // 41. 變數可用 var 推斷 TimeSpan
        var an1 = System.TimeSpan.FromMinutes(5);
        // 42. 變數可用 Enum 型別
        var ao1 = Color.Red;
        // 43. 變數可用 Nullable 型別
        int? ap1 = null;
        // 44. 變數可用 double? 型別
        double? aq1 = 3.14;
        // 45. 變數可用 bool? 型別
        bool? ar1 = null;
        // 46. 變數可用 char? 型別
        char? asd1 = null;
        // 47. 變數可用 decimal? 型別
        decimal? at1 = null;
        // 48. 變數可用 long? 型別
        long? au1 = null;
        // 49. 變數可用 float? 型別
        float? av1 = null;
        // 50. 變數可用 short? 型別
        short? aw1 = null;

        // 輸出部分變數以驗證
        Console.WriteLine($"a={a}, b={b}, c={c}, d={d}, e={e}, f={f}");
        Console.WriteLine($"G={G}, g={g}, h={h}, i={i}, j={j}, k={k}, l={l}");
        Console.WriteLine($"m={m}, n={n}, o={o}, p={p}, q={q}, r={r}, s={s}");
        Console.WriteLine($"t={t}, u={u}, v={v}, w1={w1}, x1={x1}, y1={y1}, z1={z1}");
        Console.WriteLine($"aa1={aa1}, ab1={ab1}, ac1={ac1}, ad1={ad1}, ae1={ae1}, af1={af1}");
        Console.WriteLine($"ag1={ag1}, ah1[0]={ah1[0]}, ai1.Count={ai1.Count}, aj1.Count={aj1.Count}");
        Console.WriteLine($"ak1={ak1}, al1.Name={al1.Name}, am1={am1}, an1={an1}");
        Console.WriteLine($"ao1={ao1}, ap1={ap1}, aq1={aq1}, ar1={ar1}, asd1={asd1}, at1={at1}, au1={au1}, av1={av1}, aw1={aw1}");
    }
}
