let debtorPropertyModal;
let debtorPropertyForm;

$(document).ready(function() {
    loadDebtorProperties();
    loadDebtors();

    debtorPropertyModal = new bootstrap.Modal(document.getElementById('debtorPropertyModal'));
    debtorPropertyForm = document.getElementById('debtorPropertyForm');

    $('#addBtn').click(function() {
        openDebtorPropertyModal();
    });

    $('#debtorPropertyForm').on('submit', function(e) {
        e.preventDefault();
        saveDebtorProperty();
    });

    $('#debtorPropertyTable').on('click', '.btn-delete', function() {
        const id = $(this).data('id');
        if (confirm('Удалить запись?')) {
            deleteDebtorProperty(id);
        }
    });
    
    $('#debtorPropertyTable').on('click', '.btn-edit', function() {
        const id = $(this).data('id');
        editDebtorProperty(id);
    });
});

function loadDebtors() {
    fetch('/api/debtor')
        .then(r => r.json())
        .then(data => {
            const select = $('#debtorId');
            select.empty();
            select.append('<option value="">Выберите должника</option>');
            data.forEach(d => {
                select.append(`<option value="${d.id}">${d.fullName}</option>`);
            });
        });
}

function loadDebtorProperties() {
    fetch('/api/debtorproperty')
        .then(r => r.json())
        .then(data => {
            const tbody = $('#debtorPropertyTable tbody');
            tbody.empty();
            if (data.length === 0) {
                tbody.append('<tr><td colspan="7" class="text-center empty-state"><i class="bi bi-inbox"></i><br>Нет данных</td></tr>');
                return;
            }
            data.forEach(dp => {
                tbody.append(`<tr>
<td>${dp.id}</td>
<td>${dp.debtor}</td>
<td>${dp.propertyType}</td>
<td>${dp.description || '-'}</td>
<td>${dp.estimatedValue ? dp.estimatedValue.toLocaleString('ru-RU') + ' ₽' : '-'}</td>
<td><span class="badge ${dp.isArrested ? 'bg-danger' : 'bg-success'}">${dp.isArrested ? 'Да' : 'Нет'}</span></td>
<td>
  <div class="d-flex gap-2 flex-nowrap justify-content-center">
    <button class="btn btn-light border btn-square btn-edit" title="Редактировать" data-id="${dp.id}"><i class="bi bi-pencil"></i></button>
    <button class="btn btn-danger btn-square btn-delete" title="Удалить" data-id="${dp.id}"><i class="bi bi-trash"></i></button>
  </div>
</td>
</tr>`);
            });
        })
        .catch(err => {
            console.error('Error loading debtor properties:', err);
            showNotification('Ошибка загрузки данных', 'danger');
        });
}

function deleteDebtorProperty(id) {
    fetch('/api/debtorproperty/' + id, {
        method: 'DELETE'
    })
    .then(async r => {
        if (r.ok) {
            loadDebtorProperties();
            showNotification('Имущество успешно удалено!', 'success');
        } else {
            const data = await r.json();
            showNotification(data.message || 'Ошибка удаления', 'danger');
        }
    })
    .catch(err => {
        console.error('Error deleting debtor property:', err);
        showNotification('Произошла ошибка при удалении', 'danger');
    });
}

function openDebtorPropertyModal() {
    $('#debtorPropertyModalTitle').html('<i class="bi bi-house-door me-2"></i>Добавить имущество');
    debtorPropertyForm.reset();
    $('#debtorPropertyId').val('');
    $('#isArrested').prop('checked', false);
    debtorPropertyModal.show();
}

function editDebtorProperty(id) {
    fetch('/api/debtorproperty/' + id + '/edit')
        .then(r => {
            if (!r.ok) throw new Error('Ошибка загрузки данных');
            return r.json();
        })
        .then(data => {
            $('#debtorPropertyModalTitle').html('<i class="bi bi-house-door me-2"></i>Редактировать имущество');
            $('#debtorPropertyId').val(data.id);
            $('#debtorId').val(data.debtorId);
            $('#propertyType').val(data.propertyType);
            $('#description').val(data.description || '');
            $('#estimatedValue').val(data.estimatedValue || '');
            $('#isArrested').prop('checked', data.isArrested === true);
            debtorPropertyModal.show();
        })
        .catch(err => {
            console.error('Error loading debtor property:', err);
            showNotification('Ошибка загрузки данных', 'danger');
        });
}

function saveDebtorProperty() {
    const formData = {
        debtorId: parseInt($('#debtorId').val()),
        propertyType: $('#propertyType').val(),
        description: $('#description').val() || null,
        estimatedValue: $('#estimatedValue').val() ? parseFloat($('#estimatedValue').val()) : null,
        isArrested: $('#isArrested').is(':checked')
    };

    const id = $('#debtorPropertyId').val();
    const url = id ? `/api/debtorproperty/${id}` : '/api/debtorproperty';
    const method = id ? 'PUT' : 'POST';

    fetch(url, {
        method: method,
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(formData)
    })
    .then(async r => {
        const data = await r.json();
        if (r.ok) {
            debtorPropertyModal.hide();
            loadDebtorProperties();
            showNotification('Имущество успешно сохранено!', 'success');
        } else {
            handleErrors(data);
        }
    })
    .catch(err => {
        console.error('Error saving debtor property:', err);
        showNotification('Произошла ошибка при сохранении', 'danger');
    });
}

function handleErrors(errorData) {
    $('.is-invalid').removeClass('is-invalid');
    $('.field-error').remove();
    
    if (errorData.message) {
        showNotification(errorData.message, 'danger');
        return;
    }
    
    if (errorData.errors) {
        let hasErrors = false;
        Object.keys(errorData.errors).forEach(field => {
            const fieldName = field.charAt(0).toLowerCase() + field.slice(1);
            const input = $(`#${fieldName}`).length ? $(`#${fieldName}`) : $(`[name="${fieldName}"]`);
            
            if (input.length) {
                hasErrors = true;
                input.addClass('is-invalid');
                const errorMessages = errorData.errors[field];
                
                let errorText = '';
                if (Array.isArray(errorMessages)) {
                    errorText = errorMessages[0];
                } else if (typeof errorMessages === 'object' && errorMessages.Errors) {
                    errorText = Array.isArray(errorMessages.Errors) ? errorMessages.Errors[0] : errorMessages.Errors;
                } else if (typeof errorMessages === 'string') {
                    errorText = errorMessages;
                }
                
                if (errorText) {
                    input.after(`<div class="field-error text-danger small mt-1">${errorText}</div>`);
                }
            }
        });
        
        if (hasErrors) {
            showNotification('Пожалуйста, исправьте ошибки в форме', 'danger');
        }
    }
}

function showNotification(message, type) {
    const notification = $('<div>')
        .addClass(`alert alert-${type} alert-dismissible fade show position-fixed`)
        .css({ top: '20px', right: '20px', 'z-index': '9999', 'min-width': '300px' })
        .html(`${message}<button type="button" class="btn-close" data-bs-dismiss="alert"></button>`);
    
    $('body').append(notification);
    
    setTimeout(() => {
        notification.alert('close');
    }, 5000);
}

