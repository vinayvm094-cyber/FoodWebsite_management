// Payment Validation JavaScript
// External file to avoid Razor parsing conflicts

$(document).ready(function() {
    // Payment method selection
    $('input[name="PaymentMethod"]').change(function() {
        $('.payment-details').hide();
        $('#payButton').prop('disabled', true);
        
        var selectedMethod = $(this).val();
        if (selectedMethod) {
            $('#' + selectedMethod.toLowerCase() + 'Details').show();
            validatePaymentForm();
        }
    });

    // Form validation on input change
    $('#paymentForm input, #paymentForm select').on('input change', function() {
        validatePaymentForm();
    });

    // Form submission
    $('#paymentForm').submit(function(e) {
        e.preventDefault();
        
        if (!validatePaymentForm()) {
            return false;
        }

        // Show processing modal
        $('#processingModal').modal('show');

        // Submit payment
        $.ajax({
            url: '/Customer/ProcessPayment', // Will be updated by Razor
            type: 'POST',
            data: $(this).serialize(),
            success: function(response) {
                $('#processingModal').modal('hide');
                
                if (response.success) {
                    if (response.redirectUrl) {
                        window.location.href = response.redirectUrl;
                    } else {
                        alert(response.message);
                        window.location.href = '/Customer/MyOrders'; // Will be updated by Razor
                    }
                } else {
                    alert('Payment failed: ' + response.message);
                }
            },
            error: function() {
                $('#processingModal').modal('hide');
                alert('An error occurred while processing payment. Please try again.');
            }
        });
    });
});

// Validate entire payment form
function validatePaymentForm() {
    var selectedMethod = $('input[name="PaymentMethod"]:checked').val();
    var isValid = false;
    
    if (!selectedMethod) {
        $('#payButton').prop('disabled', true);
        return false;
    }
    
    switch (selectedMethod) {
        case 'Card':
            isValid = validateCardDetails();
            break;
        case 'UPI':
            isValid = validateUpiDetails();
            break;
        case 'NetBanking':
            isValid = validateNetBankingDetails();
            break;
        case 'Wallet':
            isValid = validateWalletDetails();
            break;
        default:
            isValid = false;
    }
    
    $('#payButton').prop('disabled', !isValid);
    return isValid;
}

// Validate card payment details
function validateCardDetails() {
    var cardNumber = $('#cardNumber').val().replace(/\s/g, '');
    var cardName = $('#cardName').val().trim();
    var expiryMonth = $('#expiryMonth').val();
    var expiryYear = $('#expiryYear').val();
    var cvv = $('#cvv').val();
    
    if (!cardNumber || cardNumber.length < 13 || cardNumber.length > 19) {
        return false;
    }
    
    if (!cardName || cardName.length < 2) {
        return false;
    }
    
    if (!expiryMonth || !expiryYear) {
        return false;
    }
    
    if (!cvv || cvv.length < 3 || cvv.length > 4) {
        return false;
    }
    
    return true;
}

// Validate UPI payment details
function validateUpiDetails() {
    var upiId = $('#upiId').val().trim();
    
    if (!upiId) {
        return false;
    }
    
    // Check if UPI ID contains @ symbol (using safe method)
    var atSymbol = String.fromCharCode(64); // ASCII code for @ symbol
    if (upiId.indexOf(atSymbol) === -1) {
        return false;
    }
    
    // Basic UPI ID format validation
    var parts = upiId.split(atSymbol);
    if (parts.length !== 2 || parts[0].length === 0 || parts[1].length === 0) {
        return false;
    }
    
    return true;
}

// Validate net banking details
function validateNetBankingDetails() {
    var bankName = $('#bankName').val();
    return bankName && bankName !== '';
}

// Validate wallet details
function validateWalletDetails() {
    var walletType = $('#walletType').val();
    var walletNumber = $('#walletNumber').val().trim();
    
    if (!walletType || walletType === '') {
        return false;
    }
    
    if (!walletNumber || walletNumber.length < 10) {
        return false;
    }
    
    return true;
}

// Format card number with spaces
function formatCardNumber(input) {
    var value = input.replace(/\s+/g, '').replace(/[^0-9]/gi, '');
    var formattedValue = value.match(/.{1,4}/g)?.join(' ') || value;
    return formattedValue;
}

// Format CVV (numbers only)
function formatCvv(input) {
    return input.replace(/[^0-9]/g, '');
}

// Initialize card number formatting
$(document).ready(function() {
    $('#cardNumber').on('input', function() {
        this.value = formatCardNumber(this.value);
    });
    
    $('#cvv').on('input', function() {
        this.value = formatCvv(this.value);
    });
});

// UPI ID validation with user feedback
function validateUpiIdWithFeedback() {
    var upiId = $('#upiId').val().trim();
    var feedbackElement = $('#upiIdFeedback');
    
    if (!upiId) {
        if (feedbackElement.length) {
            feedbackElement.text('Please enter your UPI ID').removeClass('text-success').addClass('text-danger');
        }
        return false;
    }
    
    var atSymbol = String.fromCharCode(64);
    if (upiId.indexOf(atSymbol) === -1) {
        if (feedbackElement.length) {
            feedbackElement.text('UPI ID must contain @ symbol (e.g., name@paytm)').removeClass('text-success').addClass('text-danger');
        }
        return false;
    }
    
    var parts = upiId.split(atSymbol);
    if (parts.length !== 2 || parts[0].length === 0 || parts[1].length === 0) {
        if (feedbackElement.length) {
            feedbackElement.text('Please enter a valid UPI ID format').removeClass('text-success').addClass('text-danger');
        }
        return false;
    }
    
    if (feedbackElement.length) {
        feedbackElement.text('Valid UPI ID format').removeClass('text-danger').addClass('text-success');
    }
    return true;
}

// Add real-time UPI validation feedback
$(document).ready(function() {
    $('#upiId').on('input blur', function() {
        validateUpiIdWithFeedback();
        validatePaymentForm();
    });
});

// Export functions for use in other scripts
if (typeof module !== 'undefined' && module.exports) {
    module.exports = {
        validatePaymentForm,
        validateCardDetails,
        validateUpiDetails,
        validateNetBankingDetails,
        validateWalletDetails,
        formatCardNumber,
        formatCvv
    };
}
