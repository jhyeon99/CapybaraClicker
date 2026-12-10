using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;

// 서버가 준 출석 보상 CSV 글을 CsvHelper로 읽어 AttendanceRewardTable로 바꾸는 클래스.
// 첫 줄은 머리글 Day,Type,Amount 이고 Type은 Gold 또는 Gem이다.
public static class AttendanceRewardCsvParser
{
    // CSV 한 줄을 받는 틀. 열 이름이 머리글과 같다.
    private class Row
    {
        public int Day { get; set; }

        public CurrencyType Type { get; set; }

        public double Amount { get; set; }
    }

    public static AttendanceRewardTable Parse(string csvText)
    {
        // 글이 비어 있으면 읽을 수 없다.
        if (string.IsNullOrWhiteSpace(csvText))
        {
            throw new FormatException("출석 보상 CSV가 비어 있습니다.");
        }

        // 언어 설정과 상관없이 같은 숫자 형식으로 읽고, 칸 앞뒤 공백은 지운다.
        CsvConfiguration config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            TrimOptions = TrimOptions.Trim,
        };

        List<AttendanceReward> rewards = new List<AttendanceReward>();
        try
        {
            // 한 줄씩 읽어 보상으로 옮긴다. 위치는 Day로 정해지므로 줄 순서는 상관없다.
            using (StringReader stringReader = new StringReader(csvText))
            using (CsvReader csv = new CsvReader(stringReader, config))
            {
                foreach (Row row in csv.GetRecords<Row>())
                {
                    rewards.Add(new AttendanceReward(row.Day, row.Type, row.Amount));
                }
            }
        }
        catch (CsvHelperException exception)
        {
            // 머리글이 없거나 숫자·재화 종류가 틀리면 어디가 틀렸는지 담아 알린다.
            throw new FormatException("출석 보상 CSV를 읽을 수 없습니다: " + exception.Message, exception);
        }

        return new AttendanceRewardTable(rewards);
    }
}
