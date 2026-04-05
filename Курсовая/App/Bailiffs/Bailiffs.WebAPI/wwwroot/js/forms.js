// Универсальная обработка форм через AJAX

document.addEventListener('DOMContentLoaded', function() {
    // Обработка всех форм создания и редактирования
    const forms = document.querySelectorAll('form[data-ajax="true"]');
    
    forms.forEach(form => {
        form.addEventListener('submit', function(e) {
            e.preventDefault();
            handleFormSubmit(form);
        });
    });
});

async function handleFormSubmit(form) {
    const submitButton = form.querySelector('button[type="submit"]');
    const originalText = submitButton ? submitButton.textContent : '';
    const formData = new FormData(form);
    const action = form.getAttribute('action');
    const method = form.getAttribute('method') || 'POST';
    
    // Показываем индикатор загрузки
    if (submitButton) {
        submitButton.disabled = true;
        submitButton.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Сохранение...';
    }
    
    // Собираем данные формы
    const data = {};
    formData.forEach((value, key) => {
        const input = form.querySelector(`[name="${key}"]`);
        if (!input) return;
        
        // Обработка чекбоксов
        if (input.type === 'checkbox') {
            data[key] = input.checked;
        } 
        // Обработка пустых значений для чисел
        else if (input.type === 'number' && value === '') {
            data[key] = null;
        }
        // Обработка пустых значений для дат
        else if ((input.type === 'date' || input.type === 'datetime-local') && value === '') {
            data[key] = null;
        }
        else {
            data[key] = value;
        }
    });
    
    try {
        const response = await fetch(action, {
            method: method,
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: JSON.stringify(data)
        });
        
        if (response.ok) {
            const result = await response.json();
            if (result.success) {
                showNotification('Операция выполнена успешно!', 'success');
                setTimeout(() => {
                    window.location.href = result.redirectUrl || '/';
                }, 1000);
            } else {
                showNotification(result.message || 'Произошла ошибка', 'danger');
                displayValidationErrors(result.errors || {});
            }
        } else {
            const error = await response.json().catch(() => ({ message: 'Ошибка сервера' }));
            showNotification(error.message || 'Произошла ошибка при сохранении', 'danger');
        }
    } catch (error) {
        console.error('Error:', error);
        showNotification('Произошла ошибка при отправке данных', 'danger');
    } finally {
        // Восстанавливаем кнопку
        if (submitButton) {
            submitButton.disabled = false;
            submitButton.textContent = originalText;
        }
    }
}

function getAntiForgeryToken() {
    const token = document.querySelector('input[name="__RequestVerificationToken"]');
    return token ? token.value : '';
}

function displayValidationErrors(errors) {
    // Очищаем предыдущие ошибки
    document.querySelectorAll('.field-error').forEach(el => el.remove());
    document.querySelectorAll('.is-invalid').forEach(el => el.classList.remove('is-invalid'));
    
    // Показываем новые ошибки
    Object.keys(errors).forEach(field => {
        const input = document.querySelector(`[name="${field}"]`);
        if (input) {
            input.classList.add('is-invalid');
            const errorDiv = document.createElement('div');
            errorDiv.className = 'field-error text-danger small mt-1';
            errorDiv.textContent = Array.isArray(errors[field]) ? errors[field][0] : errors[field];
            input.parentElement.appendChild(errorDiv);
        }
    });
}

function showNotification(message, type = 'success') {
    const notification = document.createElement('div');
    notification.className = `alert alert-${type} alert-dismissible fade show position-fixed`;
    notification.style.cssText = 'top: 20px; right: 20px; z-index: 9999; min-width: 300px;';
    notification.innerHTML = `
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    
    document.body.appendChild(notification);
    
    setTimeout(() => {
        notification.remove();
    }, 5000);
}

// Загрузка данных для редактирования
async function loadEditData(url, formId) {
    try {
        const response = await fetch(url);
        if (response.ok) {
            const data = await response.json();
            populateForm(formId, data);
        }
    } catch (error) {
        console.error('Error loading data:', error);
    }
}

function populateForm(formId, data) {
    const form = document.getElementById(formId);
    if (!form) return;
    
    Object.keys(data).forEach(key => {
        const input = form.querySelector(`[name="${key}"]`);
        if (input) {
            if (input.type === 'checkbox') {
                input.checked = data[key] === true || data[key] === 'true';
            } else if (input.type === 'date') {
                // Форматируем дату для input[type="date"]
                if (data[key]) {
                    let dateStr = data[key];
                    // Если это строка в формате "YYYY-MM-DD" или DateOnly
                    if (typeof dateStr === 'string') {
                        // Убираем время если есть
                        dateStr = dateStr.split('T')[0];
                        input.value = dateStr;
                    } else {
                        const date = new Date(dateStr);
                        input.value = date.toISOString().split('T')[0];
                    }
                }
            } else if (input.type === 'datetime-local') {
                // Обработка datetime-local
                if (data[key]) {
                    let dateStr = data[key];
                    if (typeof dateStr === 'string') {
                        // Конвертируем в формат для datetime-local (YYYY-MM-DDTHH:mm)
                        const date = new Date(dateStr);
                        const year = date.getFullYear();
                        const month = String(date.getMonth() + 1).padStart(2, '0');
                        const day = String(date.getDate()).padStart(2, '0');
                        const hours = String(date.getHours()).padStart(2, '0');
                        const minutes = String(date.getMinutes()).padStart(2, '0');
                        input.value = `${year}-${month}-${day}T${hours}:${minutes}`;
                    }
                }
            } else {
                input.value = data[key] || '';
            }
        }
    });
}

