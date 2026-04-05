let debtorModal;
let debtorForm;

$(document).ready(function() {
    loadDebtors();

    debtorModal = new bootstrap.Modal(document.getElementById('debtorModal'));
    debtorForm = document.getElementById('debtorForm');

    $('#addBtn').click(function() {
        openDebtorModal();
    });

    $('#debtorForm').on('submit', function(e) {
        e.preventDefault();
        saveDebtor();
    });

    $('#debtorTable').on('click', '.btn-delete', function() {
        const id = $(this).data('id');
        if (confirm('Удалить запись?')) {
            deleteDebtor(id);
        }
    });
    
    $('#debtorTable').on('click', '.btn-edit', function() {
        const id = $(this).data('id');
        editDebtor(id);
    });
});

function loadDebtors() {
    fetch('/api/debtor')
        .then(r => r.json())
        .then(data => {
            const tbody = $('#debtorTable tbody');
            tbody.empty();
            if (data.length === 0) {
                tbody.append('<tr><td colspan="7" class="text-center empty-state"><i class="bi bi-inbox"></i><br>Нет данных</td></tr>');
                return;
            }
            data.forEach(d => {
                tbody.append(`<tr>
<td>${d.id}</td>
<td>${d.fullName}</td>
<td>${d.passport || '-'}</td>
<td>${d.address || '-'}</td>
<td>${d.phone || '-'}</td>
<td><span class="badge ${d.isActive ? 'bg-success' : 'bg-secondary'}">${d.isActive ? 'Да' : 'Нет'}</span></td>
<td>
  <div class="d-flex gap-2 flex-nowrap justify-content-center">
    <button class="btn btn-light border btn-square btn-edit" title="Редактировать" data-id="${d.id}"><i class="bi bi-pencil"></i></button>
    <button class="btn btn-danger btn-square btn-delete" title="Удалить" data-id="${d.id}"><i class="bi bi-trash"></i></button>
  </div>
</td>
</tr>`);
            });
        })
        .catch(err => {
            console.error('Error loading debtors:', err);
            showNotification('Ошибка загрузки данных', 'danger');
        });
}

function deleteDebtor(id) {
    fetch('/api/debtor/' + id, {
        method: 'DELETE'
    })
    .then(async r => {
        if (r.ok) {
            loadDebtors();
            showNotification('Должник успешно удален!', 'success');
        } else {
            const data = await r.json();
            showNotification(data.message || 'Ошибка удаления', 'danger');
        }
    })
    .catch(err => {
        console.error('Error deleting debtor:', err);
        showNotification('Произошла ошибка при удалении', 'danger');
    });
}

function openDebtorModal() {
    $('#debtorModalTitle').html('<i class="bi bi-person-x me-2"></i>Добавить должника');
    debtorForm.reset();
    $('#debtorId').val('');
    $('#isActive').prop('checked', true);
    debtorModal.show();
}

function editDebtor(id) {
    fetch('/api/debtor/' + id + '/edit')
        .then(r => {
            if (!r.ok) throw new Error('Ошибка загрузки данных');
            return r.json();
        })
        .then(data => {
            $('#debtorModalTitle').html('<i class="bi bi-person-x me-2"></i>Редактировать должника');
            $('#debtorId').val(data.id);
            $('#fullName').val(data.fullName);
            $('#passport').val(data.passport || '');
            $('#address').val(data.address || '');
            $('#phone').val(data.phone || '');
            $('#isActive').prop('checked', data.isActive !== false);
            debtorModal.show();
        })
        .catch(err => {
            console.error('Error loading debtor:', err);
            showNotification('Ошибка загрузки данных', 'danger');
        });
}

function saveDebtor() {
    const formData = {
        fullName: $('#fullName').val(),
        passport: $('#passport').val() || null,
        address: $('#address').val() || null,
        phone: $('#phone').val() || null,
        isActive: $('#isActive').is(':checked')
    };

    const id = $('#debtorId').val();
    const url = id ? `/api/debtor/${id}` : '/api/debtor';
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
            debtorModal.hide();
            loadDebtors();
            showNotification('Должник успешно сохранен!', 'success');
        } else {
            handleErrors(data);
        }
    })
    .catch(err => {
        console.error('Error saving debtor:', err);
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

