using GranolaSyncBot.Models.Granola;
using System;
using System.Collections.Generic;
using System.Text;

namespace GranolaSyncBot
{
    internal static class MessageParser
    {
        public static string[] ParseGronolaNotes(NoteResponse noteResponse)
        {
            if (noteResponse.SummaryMarkdown.Length <= 2000)
            {
                return [noteResponse.SummaryMarkdown];
            }
            var summary = noteResponse.SummaryMarkdown;
            var summaryLines = summary.Split('\n');
            var messages = new List<string>();
            int totalLength = 0;
            var segmentBuilder = new StringBuilder();
            foreach (var line in summaryLines)
            {
                string parsedLine = line;
                if (parsedLine.Contains("Chat with meeting transcript")) 
                {
                    var index = line.IndexOf('[');
                    var lastIndex = line.IndexOf(']');
                    var url = line.Substring(index + 1, lastIndex - index - 1);
                    parsedLine = $"Chat with meeting transcript: {url}";
                }
                if (totalLength + parsedLine.Length + 1 > 2000)
                {
                    messages.Add(segmentBuilder.ToString());
                    segmentBuilder.Clear();
                    totalLength = 0;
                }
                segmentBuilder.AppendLine(parsedLine);
                totalLength += parsedLine.Length + 1;
            }
            if (segmentBuilder.Length > 0)
            {
                messages.Add(segmentBuilder.ToString());
            }
            return messages.ToArray();
        }
    }
}
