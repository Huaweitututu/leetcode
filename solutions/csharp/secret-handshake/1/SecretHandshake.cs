using System;
using System.Collections.Generic;

public static class SecretHandshake
{
    public static string[] Commands(int commandValue)
    {
        var actions = new List<string>();

        if ((commandValue & 1) != 0)
            actions.Add("wink");

        if ((commandValue & 2) != 0)
            actions.Add("double blink");

        if ((commandValue & 4) != 0)
            actions.Add("close your eyes");

        if ((commandValue & 8) != 0)
            actions.Add("jump");

        if ((commandValue & 16) != 0)
            actions.Reverse();

        return actions.ToArray();
    }
}