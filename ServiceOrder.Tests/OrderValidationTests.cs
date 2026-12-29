using ServiceOrder.Models;
using ServiceOrder.Validation;
using System.ComponentModel.DataAnnotations;

namespace ServiceOrder.Tests
{
    /// <summary>
    /// Unit tests for order validation rules.
    /// </summary>
    public class OrderValidationTests
    {
        /// <summary>
        /// Creates a valid order based on the first
        /// supplied practice record.
        /// </summary>

        private static Order CreateValidOrder()
        {
            return new Order
            {
                OrderId = "ORDER-0001",
                CustomerId = "CUSTOMER-001",
                Total = 637m,
                Status = OrderStatus.Pending,
                CreatedDate = new DateOnly(2026, 1, 1)
            };
        }


        /// <summary>
        /// Verifies that a valid order produces
        /// no validation errors.
        /// Test case: Task 01 - T01 - Normal input.
        /// </summary>
        [Fact]
        public void Validate_WhenOrderIsValid_ReturnsNoErrors()
        {
            // Arrange
            Order order = CreateValidOrder();

            // Act

            List<ValidationResult> results = OrderValidator.Validate(order);

            // Assert

            Assert.Empty(results);
        }

        /// <summary>
        /// Verifies that an order without an identifier
        /// produces a validation error.
        /// Test case: Task 01 - T02 - Missing input.
        /// </summary>
        [Fact]
        public void Validate_WhenOrderIdIsMissing_ReturnsError()
        {
            // Arrange
            Order order = CreateValidOrder();

            order.OrderId = null;


            // Act
            List<ValidationResult> results = OrderValidator.Validate(order);

            // Assert

            ValidationResult error = Assert.Single(results);

            Assert.Equal("Order ID is required.", error.ErrorMessage);

            Assert.Contains(nameof(Order.OrderId), error.MemberNames);

        }

        /// <summary>
        /// Verifies that a negative order total
        /// produces the expected validation error.
        /// Test case: Task 01 - T03 - Constraint violation.
        /// </summary>
        [Fact]
        public void Validate_WhenTotalIsNegative_ReturnsError()
        {
            // Arrange
            Order order = CreateValidOrder();
            order.Total = -637m;


            // Act
            List<ValidationResult> results =
                OrderValidator.Validate(order);

            // Assert
            ValidationResult error = Assert.Single(results);

            Assert.Equal(
                "Total must be greater than 0.",
                error.ErrorMessage
            );

            Assert.Contains(nameof(Order.Total), error.MemberNames);

        }

        /// <summary>
        /// Verifies that the validator reports errors
        /// for multiple invalid properties.
        /// </summary>
        [Fact]
        public void Validate_WhenMultiplePropertiesAreInvalid_ReturnsAllErrors()
        {
            // Arrange
            Order order = CreateValidOrder();

            order.OrderId = null;
            order.Total = -637m;


            // Act
            List<ValidationResult> results =
                OrderValidator.Validate(order);

            // Assert
            Assert.Equal(2, results.Count);

            Assert.Contains(
                results,
                result => result.ErrorMessage == "Order ID is required."
            );

            Assert.Contains(
                results,
                result => result.ErrorMessage == "Total must be greater than 0."
            );
        }

        /// <summary>
        /// Verifies that an invalid customer ID
        /// produces the expected validation error.
        /// </summary>
        [Fact]
        public void Validate_WhenCustomerIdFormatIsInvalid_ReturnsError()
        {
            // Arrange
            Order order = CreateValidOrder();

            order.CustomerId = "Client-001";

            // Act

            List<ValidationResult> results =
                OrderValidator.Validate(order);

            // Assert

            ValidationResult error = Assert.Single(results);

            Assert.Equal(
                "Customer ID must follow the format CUSTOMER-XXX.",
                error.ErrorMessage
            );

            Assert.Contains(
                nameof(Order.CustomerId),
                error.MemberNames
            );



        }


    }
}
