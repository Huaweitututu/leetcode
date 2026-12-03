using System;

public static class Rectangles
{
    public static int Count(string[] rows)
    {
        if (rows == null || rows.Length == 0)
            return 0;

        int height = rows.Length;
        int width = rows[0].Length;
        int count = 0;

        for (int top = 0; top < height; top++)
        {
            for (int left = 0; left < width; left++)
            {
                if (rows[top][left] != '+')
                    continue;

                for (int right = left + 1; right < width; right++)
                {
                    if (rows[top][right] == '+')
                    {
                        for (int bottom = top + 1; bottom < height; bottom++)
                        {
                            if (rows[bottom][left] == '+' && rows[bottom][right] == '+')
                            {
                                if (IsRectangle(rows, top, bottom, left, right))
                                {
                                    count++;
                                }
                            }
                            else if (!IsVerticalEdge(rows[bottom][left]) || !IsVerticalEdge(rows[bottom][right]))
                            {
                                break;
                            }
                        }
                    }
                    else if (!IsHorizontalEdge(rows[top][right]))
                    {
                        break;
                    }
                }
            }
        }

        return count;
    }

    private static bool IsRectangle(string[] rows, int top, int bottom, int left, int right)
    {
        for (int col = left + 1; col < right; col++)
        {
            if (!IsHorizontalEdge(rows[top][col]) || !IsHorizontalEdge(rows[bottom][col]))
                return false;
        }

        for (int row = top + 1; row < bottom; row++)
        {
            if (!IsVerticalEdge(rows[row][left]) || !IsVerticalEdge(rows[row][right]))
                return false;
        }

        return true;
    }

    private static bool IsHorizontalEdge(char c) => c == '-' || c == '+';

    private static bool IsVerticalEdge(char c) => c == '|' || c == '+';
}