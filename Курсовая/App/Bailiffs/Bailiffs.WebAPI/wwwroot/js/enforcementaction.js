let enforcementActionModal;
let enforcementActionForm;

$(document).ready(function() {
    loadEnforcementActions();
    loadEnforcementCases();

    enforcementActionModal = new bootstrap.Modal(document.getElementById('enforcementActionModal'));
    enforcementActionForm = document.getElementById('enforcementActionForm');

    $('#addBtn').click(function() {
        openEnforcementActionModal();
    });

    $('#enforcementActionForm').on('submit', function(e) {
        e.preventDefault();
        saveEnforcementAction();
    });

    $('#enforcementActionTable').on('click', '.btn-delete', function() {
        const id = $(this).data('id');
        if (confirm('Удалить запись?')) {
            deleteEnforcementAction(id);
        }
    });
    
    $('#enforcementActionTable').on('click', '.btn-edit', function() {
        const id = $(this).data('id');
        editEnforcementAction(id);
    });
});

function loadEnforcementCases() {
    fetch('/api/enforcementcase')
        .then(r => r.json())
        .then(data => {
            const select = $('#caseId');
            select.empty();
            select.append('<option value="">Выберите производство</option>');
            data.forEach(ec => {
                select.append(`<option value="${ec.id}">${ec.caseNumber} - ${ec.debtor}</option>`);
            });
        });
}

function loadEnforcementActions() {
    fetch('/api/enforcementaction')
        .then(r => r.json())
        .then(data => {
            const tbody = $('#enforcementActionTable tbody');
            tbody.empty();
            if (data.length === 0) {
                tbody.append('<tr><td colspan="7" class="text-center empty-state"><i class="bi bi-inbox"></i><br>Нет данных</td></tr>');
                return;
            }
            data.forEach(ea => {
                tbody.append(`<tr>
<td>${ea.id}</td>
<td>${ea.case}</td>
<td>${ea.actionDate}</td>
<td>${ea.actionType}</td>
<td>${ea.description || '-'}</td>
<td>${ea.result || '-'}</td>
<td>
  <div class="d-flex gap-2 flex-nowrap justify-content-center">
    <button class="btn btn-light border btn-square btn-edit" title="Редактировать" data-id="${ea.id}"><i class="bi bi-pencil"></i></button>
    <button class="btn btn-danger btn-square btn-delete" title="Удалить" data-id="${ea.id}"><i class="bi bi-trash"></i></button>
  </div>
</td>
</tr>`);
            });
        })
        .catch(err => {
            console.error('Error loading enforcement actions:', err);
            showNotification('Ошибка загрузки данных', 'danger');
        });
}

function deleteEnforcementAction(id) {
    fetch('/api/enforcementaction/' + id, {
        method: 'DELETE'
    })
    .then(async r => {
        if (r.ok) {
            loadEnforcementActions();
            showNotification('Исполнительное действие успешно удалено!', 'success');
        } else {
            const data = await r.json();
            showNotification(data.message || 'Ошибка удаления', 'danger');
        }
    })
    .catch(err => {
        console.error('Error deleting enforcement action:', err);
        showNotification('Произошла ошибка при удалении', 'danger');
    });
}

function openEnforcementActionModal() {
    $('#enforcementActionModalTitle').html('<i class="bi bi-clipboard-data me-2"></i>Добавить исполнительное действие');
    enforcementActionForm.reset();
    $('#enforcementActionId').val('');
    enforcementActionModal.show();
}

function editEnforcementAction(id) {
    fetch('/api/enforcementaction/' + id + '/edit')
        .then(r => {
            if (!r.ok) throw new Error('Ошибка загрузки данных');
            return r.json();
        })
        .then(data => {
            $('#enforcementActionModalTitle').html('<i class="bi bi-clipboard-data me-2"></i>Редактировать исполнительное действие');
            $('#enforcementActionId').val(data.id);
            $('#caseId').val(data.caseId);
            $('#actionDate').val(data.actionDate);
            $('#actionType').val(data.actionType);
            $('#description').val(data.description || '');
            $('#result').val(data.result || '');
            enforcementActionModal.show();
        })
        .catch(err => {
            console.error('Error loading enforcement action:', err);
            showNotification('Ошибка загрузки данных', 'danger');
        });
}

function saveEnforcementAction() {
    const formData = {
        caseId: parseInt($('#caseId').val()),
        actionDate: $('#actionDate').val(),
        actionType: $('#actionType').val(),
        description: $('#description').val() || null,
        result: $('#result').val() || null
    };

    const id = $('#enforcementActionId').val();
    const url = id ? `/api/enforcementaction/${id}` : '/api/enforcementaction';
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
            enforcementActionModal.hide();
            loadEnforcementActions();
            showNotification('Исполнительное действие успешно сохранено!', 'success');
        } else {
            handleErrors(data);
        }
    })
    .catch(err => {
        console.error('Error saving enforcement action:', err);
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

