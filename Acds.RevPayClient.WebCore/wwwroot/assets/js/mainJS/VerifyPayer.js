

document.addEventListener('DOMContentLoaded', function() {
    const baseUrl = '/EbsRcm/GetVerifyPayer';
    const validateButton = document.getElementById('validateButton');
    const payerId = document.getElementById('payerId');
    const payerName = document.getElementById('payerName');
    const payerTypeList = document.getElementById('payerTypeList'); // Make sure this element exists in your HTML
    const errorMessage = document.getElementById('errorMessage');
    const successMessage = document.getElementById('successMessage');
    const generateButton = document.getElementById('generateButton');

    const validPayerName = document.getElementById('validPayerName');

    generateButton.style.display = "none";
    generateButton.disabled = true;
    validPayerName.style.display = "none";

    function getPayerDetails(payerType,number) {

        const payerId = payerType + '-' + number;
        const apiUrl = `${baseUrl}?number=${payerId}`;

        fetch(apiUrl, { method: 'GET' })
            .then(response => {
                if (!response.ok) {
                    throw new Error('Network response was not ok: ' + response.statusText);
                }
                return response.json();
            })
            .then(data => {
             

                console.log(data);

                if (data.status=='SUCCESS') {
                    errorMessage.classList.add('hidden');
                    successMessage.classList.remove('hidden');
                    successMessage.textContent = 'Number is correct. You can proceed.';
                    generateButton.style.display = "block";
                    generateButton.disabled = false;
                    payerName.classList.remove('hidden');
                    validPayerName.style.display = "flex";
                    payerName.value = data.fullname;
                    
                } else {
                    successMessage.classList.add('hidden');
                    errorMessage.classList.remove('hidden');
                    errorMessage.textContent = 'Number is not correct';
                    generateButton.style.display = "none";
                    generateButton.disabled = true;
                    validPayerName.style.display = "none";
                }
            })
            .catch(error => {
                console.error('There was a problem with the fetch operation:', error);
                alert('Validating Payer Failed. Please try again later.');
            });
    }

    function navigateToBillGeneration(payerType, number) {
        const billGenUrl ='/generatebill'
        const payerId = payerType + '-' + number;
        const apiUrl = `${billGenUrl}?number=${payerId}`;
        // similar behavior as an HTTP redirect
        window.location.replace(apiUrl);

        // similar behavior as clicking on a link
       // window.location.href = billGenUrl;
        
    }

    validateButton.addEventListener('click', function(e) {
        const number = payerId.value;
        e.preventDefault();

        if (number == null || number == '') {

            alert('Payer ID is required!');
            return;
        }
        const payerType = payerTypeList.value;
        validateButton.disabled = true;
        getPayerDetails(payerType, number);
        validateButton.disabled = false;
    });


    generateButton.addEventListener('click', function (e) {
        const number = payerId.value;
        e.preventDefault();

        if (number == null || number == '') {

            alert('Payer ID is required!');
            return;
        }
        const payerType = payerTypeList.value;
        validateButton.disabled = true;
        navigateToBillGeneration(payerType, number);
        validateButton.disabled = false;
    });
});
