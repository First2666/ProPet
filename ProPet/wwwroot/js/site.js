window.exportHtmlToPdf = function (htmlContent, fileName) {
    if (!window.jsPDF) {
        var script1 = document.createElement('script');
        script1.src = 'https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js';
        script1.onload = () => loadHtml2Canvas(htmlContent, fileName);
        document.head.appendChild(script1);
    } else {
        loadHtml2Canvas(htmlContent, fileName);
    }

    function loadHtml2Canvas(html, fileName) {
        if (!window.html2canvas) {
            var script2 = document.createElement('script');
            script2.src = 'https://cdnjs.cloudflare.com/ajax/libs/html2canvas/1.4.1/html2canvas.min.js';
            script2.onload = () => createPdf(html, fileName);
            document.head.appendChild(script2);
        } else {
            createPdf(html, fileName);
        }
    }

    function createPdf(html, fileName) {
        var container = document.createElement('div');
        container.style.position = 'absolute';
        container.style.left = '-9999px';
        container.style.width = '800px';  // กำหนดความกว้างให้เหมาะสม
        container.innerHTML = html;
        document.body.appendChild(container);

        html2canvas(container).then(canvas => {
            const imgData = canvas.toDataURL('image/png');
            const { jsPDF } = window.jspdf;
            const pdf = new jsPDF();

            const imgProps = pdf.getImageProperties(imgData);
            const pdfWidth = pdf.internal.pageSize.getWidth();
            const pdfHeight = (imgProps.height * pdfWidth) / imgProps.width;

            pdf.addImage(imgData, 'PNG', 0, 0, pdfWidth, pdfHeight);
            pdf.save(fileName);

            document.body.removeChild(container);
        });
    }
}
