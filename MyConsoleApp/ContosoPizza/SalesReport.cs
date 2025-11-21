using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace ContosoPizza
{
    public static class SalesReport
    {
        public static void GenerateReport(Dictionary<string, decimal> salesData, string outputFile)
        {
            decimal totalSales = 0;
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Sales Summary");
            sb.AppendLine("----------------------------");

            // Calculate total
            foreach (var sale in salesData)
            {
                totalSales += sale.Value;
            }

            sb.AppendLine($" Total Sales: {totalSales:C}");
            sb.AppendLine();
            sb.AppendLine(" Details:");

            // Add each file's sales
            foreach (var sale in salesData)
            {
                sb.AppendLine($"  {sale.Key}: {sale.Value:C}");
            }

            // Write to file
            File.WriteAllText(outputFile, sb.ToString());

            Console.WriteLine($"Report saved to {outputFile}");
        }
    }
}
