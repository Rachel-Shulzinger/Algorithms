
//Rachel Shulzinger

#region question1
static int[] GetMaxSubArray(int[] arr)
{
    int max2 = arr[0];
    int currentMax = arr[0];
    int start = 0, end = 0, temp = 0;

    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i] > currentMax + arr[i])
        {
            currentMax = arr[i];
            temp = i;
        }
        else
            currentMax += arr[i];

        if (currentMax > max2)
        {
            max2 = currentMax;
            start = temp;
            end = i;
        }
    }

    int[] result = new int[end - start + 1];
    for (int i = 0; i < result.Length; i++)
    {
        result[i] = arr[start + i];
    }
    return result;
}

#endregion

#region question2
public class Q2<TKey, TValue>
{
    // מחלקה פנימית לשמירת הערך יחד עם "חותמת הזמן" שלו
    private class MyObj
    {
        public TValue Value { get; set; }
        public long Time { get; set; }
    }

    private readonly Dictionary<TKey, MyObj> _table = new Dictionary<TKey, MyObj>();

    private long _currentTimer = 0;
    private long _lastSetAllTime = -1;
    private TValue _setAllValue;

    public void Set(TKey key, TValue val)
    {
        _currentTimer++;
        if (_table.ContainsKey(key))
        {
            _table[key].Value = val;
            _table[key].Time = _currentTimer;
        }
        else
        {
            _table[key] = new MyObj { Value = val, Time = _currentTimer };
        }
    }

    public TValue Get(TKey key)
    {
        if (!_table.ContainsKey(key))
        {
            Console.WriteLine("the key does not exist.");
            return default;
        }
        return _table[key].Time < _lastSetAllTime ? _setAllValue : _table[key].Value;
    }

    public void SetAll(TValue val)
    {
        _currentTimer++;
        _setAllValue = val;
        _lastSetAllTime = _currentTimer;
    }

}

#endregion

#region question3

//הפונקציה מחזירה את אורך תת הרשימה לא יורדת מקסימלית
static LinkedList<int> MaxNonDownList(LinkedList<int> list)
{
    if (list == null || list.First == null) return null;

    LinkedList<int> res = new LinkedList<int>();

    int n = list.Count, prev = 1;

    //מערך התוצאה הדינאמי
    int[] dp = new int[n];

    //מערך+משתנה לחילוץ הפתרון
    int[] parent = new int[n];
    int lastIndex = 0;

    //העברתי למערך את הרשימה כדי למנוע גישות חוזרות 
    //ומיותרות שוב ושוב שהיו גורמות לסיבוכיות להיות O(n^2)
    int[] values = list.ToArray();


    for (int i = 0; i < n; i++)
    {
        dp[i] = 1;
        parent[i] = -1;

        for (int j = 0; j < i; j++)
        {
            if (values[i] >= values[j] && dp[i] < dp[j] + 1)
            {
                dp[i] = dp[j] + 1;
                parent[i] = j;
            }
        }

        if (dp[i] > dp[lastIndex])
        {
            lastIndex = i;
        }
    }
    //חילוץ הפתרון על ידי העתקה לרשימה res
    int curr = lastIndex;
    while (curr != -1)
    {
        res.AddFirst(values[curr]);
        curr = parent[curr];
    }
    return res;
}


#endregion

#region question4
static int FindSubArraySumExactlyX(int[] arr, int x)
{
    int currentSum = 0;
    int count = 0;
    Dictionary<int, int> dict = new Dictionary<int, int>();

    dict[0]=1; 
    for (int i = 0; i < arr.Length; i++)
    {
        currentSum += arr[i];

        if (dict.ContainsKey(currentSum - x))
        {
            count += dict[currentSum - x];
        }
        if (dict.ContainsKey(currentSum))
        {
            dict[currentSum]++;
        }
        else
        {
            dict[currentSum] = 1;
        }
    }
    return count;
}

 /*logic:
 * in the dictionary i keep the sum until the current index and how many times it appears.
 * the time complexity is O(n) because we traverse the array once, 
 * and each dictionary operation is O(1) on average.
 * the space complexity is O(n) in the worst case,
 * if all the sums are different, we will store n sums in the dictionary.
 */

#endregion

#region question5

static int SurpriseEggs(int N, int S, int T)
{
    return Math.Max(N - T + 1, N - S + 1);
}


/*logic:
 * I calculated the 'Worst Case Scenario'.
 * I find out how many 'wrong' eggs exist for each type (toys and stickers).
 * To be 100% sure I have both, I have to assume I might pick all the 'wrong' eggs first,
 * and then I need just one more to get what was missing.
 */


#endregion