using ServiceOrder.Models;
using System.ComponentModel.DataAnnotations;

namespace ServiceOrder.Validation
{
    /// <summary>
    /// Provides validation functionality for order models.
    /// </summary>
    public static class OrderValidator
    {
        /// <summary>
        /// Validates all property-level validation attributes
        /// of the supplied order.
        /// </summary>
        /// <param name="order">
        /// The order to validate.
        /// </param>
        /// <returns>
        /// A list of validation errors.
        /// An empty list indicates successful validation.
        /// </returns>
        public static List<ValidationResult> Validate(Order order)
        {
            ValidationContext context = new ValidationContext(order);

            List<ValidationResult> results = new List<ValidationResult>();

            Validator.TryValidateObject(
                order,
                context,
                results,
                validateAllProperties: true

            );

            return results;

        }

    }
}
