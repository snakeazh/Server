namespace GameServer.Game.Application;

public sealed record PacketEnvelope(
    string RawText,
    string Command,
    string Payload,
    string? RequestId)
{
    public static bool TryParse(string rawText, out PacketEnvelope? envelope, out string error)
    {
        envelope = null;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(rawText))
        {
            error = "empty_packet";
            return false;
        }

        var text = rawText.Trim();

        // 格式1: requestId|command|payload
        // 格式2: command|payload
        if (text.Contains('|'))
        {
            var parts = text.Split('|', 3, StringSplitOptions.None);
            if (parts.Length >= 2)
            {
                if (parts.Length == 2)
                {
                    var command = parts[0].Trim();
                    if (string.IsNullOrEmpty(command))
                    {
                        error = "empty_command";
                        return false;
                    }

                    envelope = new PacketEnvelope(text, command, parts[1], null);
                    return true;
                }

                var requestId = string.IsNullOrWhiteSpace(parts[0]) ? null : parts[0].Trim();
                var cmd = parts[1].Trim();
                if (string.IsNullOrEmpty(cmd))
                {
                    error = "empty_command";
                    return false;
                }

                envelope = new PacketEnvelope(text, cmd, parts[2], requestId);
                return true;
            }
        }

        // 格式3: command payload
        var segments = text.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length == 0 || string.IsNullOrWhiteSpace(segments[0]))
        {
            error = "empty_command";
            return false;
        }

        var payload = segments.Length > 1 ? segments[1] : string.Empty;
        envelope = new PacketEnvelope(text, segments[0], payload, null);
        return true;
    }
}
