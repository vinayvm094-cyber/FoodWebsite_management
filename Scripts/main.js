// FoodWebsite Main JavaScript File

// Initialize when document is ready
$(document).ready(function() {
    console.log('FoodWebsite loaded successfully');

    // Initialize tooltips if Bootstrap is available
    if (typeof bootstrap !== 'undefined') {
        var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
            return new bootstrap.Tooltip(tooltipTriggerEl);
        });
    }

    // Auto-hide alerts after 5 seconds
    setTimeout(function() {
        $('.alert').fadeOut();
    }, 5000);

    // Initialize image loading
    initializeImageLoading();
});

// Image handling functions
function handleImageError(img, size) {
    // Prevent infinite error loops
    if (img.src.includes('placeholder')) {
        return;
    }

    // Set appropriate placeholder based on size
    var width, height;
    switch(size) {
        case 'large':
            width = 600; height = 400;
            break;
        case 'small':
            width = 50; height = 50;
            break;
        default:
            width = 400; height = 300;
    }

    img.src = 'https://via.placeholder.com/' + width + 'x' + height + '/f8f9fa/6c757d?text=No+Image';
    img.classList.remove('loading');
    img.style.opacity = '0.8';

    // Add a subtle fade-in effect
    img.style.transition = 'opacity 0.3s ease';
}

function initializeImageLoading() {
    // Add loading class to all food images initially
    $('.food-image').each(function() {
        if (!this.complete) {
            $(this).addClass('loading');
        }
    });

    // Handle image load events
    $('.food-image').on('load', function() {
        $(this).removeClass('loading');
    });
}

// Cart functionality
function updateCartCount() {
    // This function can be called after cart operations
    // Implementation depends on your cart system
}

// Form validation helpers
function validateForm(formId) {
    var form = document.getElementById(formId);
    if (form) {
        return form.checkValidity();
    }
    return true;
}
