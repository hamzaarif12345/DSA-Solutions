
public class Solution {
    int a;int b;

    public int NumIslands(char[][] grid) {
        a = grid.Length;
        b = grid[0].Length;
        int count = 0;
        for (int i = 0; i < a; i++) {
            for (int j = 0; j < b; j++) {
                if (grid[i][j] == '1') {
                    count++;  // Found a new island
                    dfs(i, j, grid);
                }
            }
        }
        return count;
    }
    private void dfs(int i, int j, char[][] grid) {
        if (i < 0 || i >= a || j < 0 || j >= b ||
            grid[i][j] != '1') {
            return;
        }
        grid[i][j] = '*';
        int[,] dir = {{-1, 0},{1, 0},{0, -1},{0, 1}};
        for (int k = 0; k < 4; k++) {
            int x = i + dir[k, 0];
            int y = j + dir[k, 1];
            dfs(x, y, grid);
        }
    }
}
