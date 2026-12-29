using ServiceOrder.Models;
using ServiceOrder.Validation;
using System.Globalization;
using System.ComponentModel.DataAnnotations;

namespace ServiceOrder.Data
{
    /// <summary>
    /// Loads order records from the supplied CSV file
    /// and converts them into strongly typed Order objects.
    /// </summary>
    /// <remarks>
    /// The loader is designed for the supplied practice data.
    /// Each order is validated before being added to the list.
    /// </remarks>
    public static class OrderCsvLoader
    {
        /// <summary>
        /// Reads and validates orders from a CSV file.
        /// </summary>
        /// <param name="filePath">
        /// The path to the CSV input file.
        /// </param>
        /// <returns>
        /// A list of validated orders.
        /// </returns>
        /// <exception cref="InvalidDataException">
        /// Thrown when a record contains invalid data
        /// or an incorrect number of fields.
        /// </exception>
        public static List<Order> Load(string filePath)
        {
            List<Order> orders = new List<Order>();

            // Read all lines from the CSV file.
            string[] lines = File.ReadAllLines(filePath);

            // Ensure the CSV uses the expected column structure.
            if (lines.Length == 0 ||
                lines[0] != "order_id,customer_id,total,status,created_date")
            {
                throw new InvalidDataException("Invalid CSV header.");
            }

            // Skip the header and process each record.
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                string[] fields = line.Split(',');

                // Check the number of fields.
                if (fields.Length != 5)
                {
                    throw new InvalidDataException(
                        $"Invalid number of fields in line {i + 1}.");
                }

                // Convert the total to decimal.
                if (!decimal.TryParse(
                    fields[2],
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal total))
                {
                    throw new InvalidDataException(
                        $"Invalid total in line {i + 1}."
                        );
                }

                // Convert the status to OrderStatus.
                OrderStatus orderStatus = fields[3] switch
                {
                    "pending" => OrderStatus.Pending,
                    "open" => OrderStatus.Open,
                    "closed" => OrderStatus.Closed,

                    _ => throw new InvalidDataException(
                        $"Invalid order status in line {i + 1}."
                        )
                };


                // Convert the creation date to DateOnly.
                if (!DateOnly.TryParseExact(
                    fields[4],
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateOnly createdDate))
                {
                    throw new InvalidDataException(
                        $"Invalid date in line {i + 1}.");
                }

                // Create an order from the CSV record.
                Order order = new Order
                {
                    OrderId = fields[0],
                    CustomerId = fields[1],
                    Total = total,
                    Status = orderStatus,
                    CreatedDate = createdDate
                };

                // Validate the order before adding it.
                List<ValidationResult> results = OrderValidator.Validate(order);

                if (results.Count > 0)
                {
                    throw new InvalidDataException(
                        $"Order validation failed in line {i + 1}."
                    );
                }

                // Add the validated order to the list.
                orders.Add(order);

            }

            // Return all validated orders.
            return orders;
        }

    }
}
