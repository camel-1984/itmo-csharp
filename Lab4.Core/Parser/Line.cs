namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class Line
{
    public string Command { get; private set; } = string.Empty;

    public IList<string> Args { get; private set; } = new List<string>();

    public Dictionary<string, string> Flags { get; private set; } = new Dictionary<string, string>();

    public void Parse(string request)
    {
        if (string.IsNullOrWhiteSpace(request))
        {
            Command = string.Empty;
            Args = new List<string>();
            Flags = new Dictionary<string, string>();
            return;
        }

        string[] tokens = request.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (tokens.Length == 0)
        {
            Command = string.Empty;
            Args = new List<string>();
            Flags = new Dictionary<string, string>();
            return;
        }

        Command = tokens[0];

        var args = new List<string>();
        var flags = new Dictionary<string, string>();

        for (int i = 1; i < tokens.Length; i++)
        {
            string token = tokens[i];

            if (token.StartsWith('-'))
            {
                string flagName = token.TrimStart('-');

                if (i + 1 < tokens.Length)
                {
                    flags[flagName] = tokens[i + 1];
                    i++;
                }
                else
                {
                    throw new ArgumentException($"Flag '{flagName}' has no value.");
                }
            }
            else
            {
                args.Add(token);
            }
        }

        Args = args;
        Flags = flags;
    }
}