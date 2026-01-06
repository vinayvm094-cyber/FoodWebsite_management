// Login Modal JavaScript
document.addEventListener('DOMContentLoaded', function() {
    // Login Modal functionality
    var loginModal = document.getElementById('loginModal');
    var loginForm = document.getElementById('loginModalForm');
    var loginButton = loginForm ? loginForm.querySelector('.btn-login-modal') : null;
    var emailInput = document.getElementById('modalEmail');
    var passwordInput = document.getElementById('modalPassword');
    
    // Auto-focus email field when modal opens
    if (loginModal && emailInput) {
        loginModal.addEventListener('shown.bs.modal', function() {
            emailInput.focus();
        });
    }
    
    // Clear form when modal is hidden
    if (loginModal && loginForm) {
        loginModal.addEventListener('hidden.bs.modal', function() {
            loginForm.reset();
            // Remove validation classes
            var inputs = loginForm.querySelectorAll('.form-control');
            for (var i = 0; i < inputs.length; i++) {
                inputs[i].classList.remove('is-valid', 'is-invalid');
            }
            // Reset button state
            if (loginButton) {
                loginButton.innerHTML = '<i class="fas fa-sign-in-alt me-2"></i>Sign In';
                loginButton.disabled = false;
            }
        });
    }
    
    // Add loading state to login button
    if (loginForm && loginButton) {
        loginForm.addEventListener('submit', function(e) {
            loginButton.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>Signing In...';
            loginButton.disabled = true;
        });
    }
    
    // Add input validation feedback
    function addValidationFeedback(input) {
        if (input) {
            input.addEventListener('blur', function() {
                if (this.value.trim() === '') {
                    this.classList.add('is-invalid');
                    this.classList.remove('is-valid');
                } else if (this.type === 'email' && this.value.indexOf('@') === -1) {
                    this.classList.add('is-invalid');
                    this.classList.remove('is-valid');
                } else {
                    this.classList.remove('is-invalid');
                    this.classList.add('is-valid');
                }
            });
            
            input.addEventListener('input', function() {
                this.classList.remove('is-invalid', 'is-valid');
            });
        }
    }
    
    addValidationFeedback(emailInput);
    addValidationFeedback(passwordInput);
    
    // Add enter key support for form submission
    if (emailInput && passwordInput) {
        var inputs = [emailInput, passwordInput];
        for (var i = 0; i < inputs.length; i++) {
            inputs[i].addEventListener('keypress', function(e) {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    if (loginForm) {
                        loginForm.submit();
                    }
                }
            });
        }
    }
    
    // Add password visibility toggle
    var passwordField = document.getElementById('modalPassword');
    if (passwordField) {
        var toggleButton = document.createElement('button');
        toggleButton.type = 'button';
        toggleButton.className = 'btn btn-outline-secondary password-toggle';
        toggleButton.innerHTML = '<i class="fas fa-eye"></i>';
        toggleButton.style.cssText = 'position: absolute; right: 15px; top: 50%; transform: translateY(-50%); z-index: 10; border: none; background: transparent; color: #6c757d; padding: 5px;';
        
        passwordField.parentElement.style.position = 'relative';
        passwordField.parentElement.appendChild(toggleButton);
        
        toggleButton.addEventListener('click', function() {
            var type = passwordField.getAttribute('type') === 'password' ? 'text' : 'password';
            passwordField.setAttribute('type', type);
            this.innerHTML = type === 'password' ? '<i class="fas fa-eye"></i>' : '<i class="fas fa-eye-slash"></i>';
        });
    }
});
