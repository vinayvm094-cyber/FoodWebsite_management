// UPI Payment Validation and Functionality
// This file contains all UPI-related JavaScript functions

// UPI ID validation using regex (safe in external JS file)
function isValidUpiId(upiId) {
    if (!upiId || typeof upiId !== 'string') return false;
    
    // Use regex safely in external JS file
    const upiPattern = /^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+$/;
    return upiPattern.test(upiId);
}

// Alternative validation function (character-by-character)
function isValidUpiIdSafe(upiId) {
    if (!upiId || typeof upiId !== 'string') return false;
    
    // Check basic format: something@something
    const atIndex = upiId.indexOf('@');
    if (atIndex <= 0 || atIndex >= upiId.length - 1) return false;
    
    const beforeAt = upiId.substring(0, atIndex);
    const afterAt = upiId.substring(atIndex + 1);
    
    // Check if parts contain only valid characters
    if (!isValidUpiPart(beforeAt) || !isValidUpiPart(afterAt)) return false;
    
    // Check minimum lengths
    if (beforeAt.length < 2 || afterAt.length < 2) return false;
    
    return true;
}

function isValidUpiPart(part) {
    for (let i = 0; i < part.length; i++) {
        const char = part.charAt(i);
        const code = char.charCodeAt(0);
        
        // Allow a-z, A-Z, 0-9, ., _, -
        if (!((code >= 48 && code <= 57) ||  // 0-9
              (code >= 65 && code <= 90) ||  // A-Z
              (code >= 97 && code <= 122) || // a-z
              char === '.' || char === '_' || char === '-')) {
            return false;
        }
    }
    return true;
}

// Input formatting functions
function formatCardNumber(input) {
    let value = input.replace(/\s+/g, '').replace(/[^0-9]/g, '');
    let formattedValue = value.match(/.{1,4}/g)?.join(' ') || value;
    return formattedValue;
}

function formatCvv(input) {
    return input.replace(/[^0-9]/g, '');
}

function formatPhoneNumber(input) {
    return input.replace(/[^0-9+\-\s()]/g, '');
}

// UPI verification function
function verifyUpiId(upiId, resultDiv, button) {
    if (!upiId) {
        resultDiv.innerHTML = '<div class="alert alert-danger"><i class="fas fa-times-circle me-2"></i>Please enter a UPI ID</div>';
        return false;
    }
    
    // Use the safe validation function
    if (!isValidUpiId(upiId)) {
        resultDiv.innerHTML = '<div class="alert alert-danger"><i class="fas fa-times-circle me-2"></i>Invalid UPI ID format</div>';
        return false;
    }
    
    // Show loading
    button.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>Verifying...';
    button.disabled = true;
    
    // Simulate verification (in real app, this would be an API call)
    setTimeout(() => {
        resultDiv.innerHTML = '<div class="alert alert-success"><i class="fas fa-check-circle me-2"></i>UPI ID verified successfully!</div>';
        button.innerHTML = '<i class="fas fa-check-circle me-2"></i>Verified';
        button.classList.remove('btn-outline-primary');
        button.classList.add('btn-success');
        button.disabled = false;
    }, 2000);
    
    return true;
}

// QR Code generation function
function generateQRCode(upiString, canvas) {
    const ctx = canvas.getContext('2d');
    canvas.width = 200;
    canvas.height = 200;
    
    // Create a simple pattern (replace with actual QR code library)
    ctx.fillStyle = '#000';
    ctx.fillRect(0, 0, 200, 200);
    ctx.fillStyle = '#fff';
    
    // Create QR-like pattern
    for (let i = 0; i < 20; i++) {
        for (let j = 0; j < 20; j++) {
            if ((i + j) % 2 === 0) {
                ctx.fillRect(i * 10, j * 10, 10, 10);
            }
        }
    }
    
    // Add text below
    ctx.fillStyle = '#000';
    ctx.font = '12px Arial';
    ctx.textAlign = 'center';
    ctx.fillText('Scan with UPI App', 100, 220);
}

// Form validation for UPI payments
function validateUpiPayment(paymentMethod) {
    if (paymentMethod !== 'UPI') return true;
    
    const upiMethodElement = document.querySelector('input[name="upiMethod"]:checked');
    if (!upiMethodElement) {
        alert('Please select a UPI payment method');
        return false;
    }
    
    const upiMethod = upiMethodElement.value;
    
    if (upiMethod === 'UPI_ID') {
        const upiId = document.getElementById('upiIdInput').value.trim();
        if (!upiId) {
            alert('Please enter and verify your UPI ID');
            return false;
        }
        if (!isValidUpiId(upiId)) {
            alert('Please enter a valid UPI ID');
            return false;
        }
    } else if (upiMethod === 'QR_CODE') {
        const transactionId = document.getElementById('transactionId').value.trim();
        if (!transactionId) {
            alert('Please complete the payment and enter the transaction ID');
            return false;
        }
    }
    
    return true;
}

// Initialize UPI functionality when DOM is ready
function initializeUpiPayment() {
    // UPI Method Selection
    document.querySelectorAll('input[name="upiMethod"]').forEach(function(radio) {
        radio.addEventListener('change', function() {
            const upiIdSection = document.getElementById('upiIdSection');
            const qrCodeSection = document.getElementById('qrCodeSection');
            
            if (this.value === 'UPI_ID') {
                upiIdSection.style.display = 'block';
                qrCodeSection.style.display = 'none';
                document.getElementById('upiIdInput').required = true;
            } else if (this.value === 'QR_CODE') {
                upiIdSection.style.display = 'none';
                qrCodeSection.style.display = 'block';
                document.getElementById('upiIdInput').required = false;
            }
        });
    });

    // UPI ID Verification
    const verifyButton = document.getElementById('verifyUpiId');
    if (verifyButton) {
        verifyButton.addEventListener('click', function() {
            const upiId = document.getElementById('upiIdInput').value.trim();
            const resultDiv = document.getElementById('upiVerificationResult');
            verifyUpiId(upiId, resultDiv, this);
        });
    }

    // QR Code Generation
    const generateButton = document.getElementById('generateQrCode');
    if (generateButton) {
        generateButton.addEventListener('click', function() {
            const amount = document.querySelector('[data-amount]')?.getAttribute('data-amount') || '0.00';
            const merchantName = 'Food Website';
            const orderId = 'ORDER_' + Date.now();
            
            // UPI payment string format
            const upiString = `upi://pay?pa=merchant@upi&pn=${merchantName}&am=${amount}&cu=USD&tn=Order Payment ${orderId}`;
            
            // Show loading
            this.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>Generating...';
            this.disabled = true;
            
            // Generate QR Code
            const canvas = document.getElementById('qrCodeCanvas');
            const placeholder = document.getElementById('qrCodePlaceholder');
            
            if (canvas && placeholder) {
                generateQRCode(upiString, canvas);
                
                // Hide placeholder and show canvas
                placeholder.style.display = 'none';
                canvas.style.display = 'block';
                
                // Show payment confirmation section
                const confirmationSection = document.getElementById('paymentConfirmation');
                if (confirmationSection) {
                    confirmationSection.style.display = 'block';
                }
            }
            
            // Update button
            setTimeout(() => {
                this.innerHTML = '<i class="fas fa-check-circle me-2"></i>QR Code Generated';
                this.classList.remove('btn-primary');
                this.classList.add('btn-success');
                this.disabled = false;
            }, 1500);
        });
    }
}

// Export functions for use in other scripts
if (typeof module !== 'undefined' && module.exports) {
    module.exports = {
        isValidUpiId,
        isValidUpiIdSafe,
        formatCardNumber,
        formatCvv,
        formatPhoneNumber,
        verifyUpiId,
        generateQRCode,
        validateUpiPayment,
        initializeUpiPayment
    };
}
