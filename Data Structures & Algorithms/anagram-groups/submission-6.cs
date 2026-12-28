public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> dict = new Dictionary<string, List<string>>();
        for(int i= 0; i < strs.Length; i++) {
            string hashCode = GetHashCode(strs[i]);
            if(dict.TryGetValue(hashCode, out var list)) {
                list.Add(strs[i]);
            } else {
                var newList = new List<string>{strs[i]};
                dict.TryAdd(hashCode, newList);
            }
        }
        return dict.Values.ToList();
    }

    private string GetHashCode(string s) {
        int[] arr = new int[26];
        for(int i = 0; i < s.Length; i++) {
            arr[s[i] - 'a'] += 1;
        }
        return string.Join("#", arr);
    }
}
