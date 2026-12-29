using System.ComponentModel.DataAnnotations;


namespace ServiceOrder.Models

{
    /// <summary>
    /// Represents a single order based on the fields defined
    /// in practice-data.csv and data-dictionary.csv.
    /// </summary>
    /// <remarks>
    /// Nullable types preserve missing input values
    /// so they can be detected during validation.
    /// </remarks>
    public class Order
    {
        /// <summary>
        /// Order identifier stored as text to preserve
        /// the prefix and leading zeros.
        /// </summary>
        [Required(ErrorMessage = "Order ID is required.")]
        [RegularExpression(@"^ORDER-[0-9]{4}$",
            ErrorMessage = "Order ID must follow the format ORDER-XXXX.")]
        public string? OrderId { get; set; }

        /// <summary>
        /// Customer identifier stored as text to preserve
        /// its original format.
        /// </summary>
        [Required(ErrorMessage = "Customer ID is required.")]
        [RegularExpression(@"^CUSTOMER-[0-9]{3}$",
            ErrorMessage = "Customer ID must follow the format CUSTOMER-XXX.")]
        public string? CustomerId { get; set; }

        /// <summary>
        /// Total order value. Decimal supports fractional amounts.
        /// The currency is not specified in the input data.
        /// </summary>
        /// <remarks>
        /// Only positive values are accepted.
        /// The maximum limit corresponds to decimal.MaxValue.
        /// Invariant culture ensures consistent parsing
        /// of the validation limits across regional settings.
        /// </remarks>
        [Required(ErrorMessage = "Total is required.")]
        [Range(typeof(decimal), "0", "79228162514264337593543950335",
            MinimumIsExclusive = true,
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "Total must be greater than 0.")]
        public decimal? Total {  get; set; }

        /// <summary>
        /// Order status represented by an enum to restrict
        /// the supported values to predefined statuses.
        /// </summary>
        [Required(ErrorMessage = "Order status is required.")]
        [EnumDataType(typeof(OrderStatus),
            ErrorMessage = "Allowed order statuses: Pending, Open, Closed.")]
        public OrderStatus? Status { get; set; }

        /// <summary>
        /// Order creation date without a time component,
        /// consistent with the supplied practice records.
        /// </summary>
        [Required(ErrorMessage = "Creation date is required.")]
        public DateOnly? CreatedDate { get; set; }   
    }
}
