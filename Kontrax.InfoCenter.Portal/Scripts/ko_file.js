var windowURL = window.URL || window.webkitURL;
ko.bindingHandlers.file = {
    init: function (element, valueAccessor) {
        $(element).change(function () {
            var file = this.files[0];
            if (ko.isObservable(valueAccessor())) {
                valueAccessor()(file);
            }
        });
    },
    update: function (element, valueAccessor, allBindingsAccessor) {
        var file = ko.utils.unwrapObservable(valueAccessor());
        var bindings = allBindingsAccessor();
        if (bindings.fileObjectURL && ko.isObservable(bindings.fileObjectURL)) {
            var oldUrl = bindings.fileObjectURL();
            if (oldUrl) {
                windowURL.revokeObjectURL(oldUrl);
            }
            bindings.fileObjectURL(file && windowURL.createObjectURL(file));
        }
        if (bindings.fileBinaryData && ko.isObservable(bindings.fileBinaryData)) {
            if (!file) {
                bindings.fileBinaryData(null);
            } else {
                var reader = new FileReader();
                reader.onload = function (e) {
                    bindings.fileBinaryData(e.target.result);
                };
                reader.readAsArrayBuffer(file);
            }
        }
    }
};

function guid() {
    var result = 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
        var r = Math.random() * 16 | 0, v = c == 'x' ? r : (r & 0x3 | 0x8);
        return v.toString(16);
    });

    return result;
}

function bytesToSize(bytes) {
    var sizes = ['Bytes', 'KB', 'MB', 'GB', 'TB'];
    if (bytes == 0) return 'n/a';
    var i = parseInt(Math.floor(Math.log(bytes) / Math.log(1024)));
    return Math.round(bytes / Math.pow(1024, i), 2) + ' ' + sizes[i];
};

function imageListModel() {
    var self = {};
    var slotModel = function () {
        var that = {};
        that.Name = ko.observable(guid());
        that.fileData = ko.observable({
            dataURL: ko.observable(),
            // can add "fileTypes" observable here, and it will override the "accept" attribute on the file input
            // fileTypes: ko.observable('.xlsx,image/png,audio/*')
            longitude: ko.observable(),
            latitude: ko.observable()
        });
        that.imageFile = ko.observable();
        that.imageObjectURL = ko.observable();
        that.imageBinary = ko.observable();
        that.imageDescription = ko.observable("");
        that.resize = function (image) {
            var offScreenCanvas = document.createElement('canvas')
            offScreenCanvas.width = 1000;
            offScreenCanvas.height = 1000;
            var ctx = offScreenCanvas.getContext("2d")
            var img = new Image();
            img.src = that.fileData().dataURL();
            ctx.drawImage(img, 0, 0, 1000, 1000);
            var highquality = offScreenCanvas.toDataURL('image/jpeg', 0.9);
            that.fileData().dataURL(highquality);
        };
        that.fileSize = ko.computed(function () {
            return (this.fileData != null && this.fileData().file && this.fileData().file() != null) ? this.fileData().file().size : 0;
        }, that);
        that.fileType = ko.computed(function () {
            return (this.fileData != null && this.fileData().file && this.fileData().file() != null) ? this.fileData().file().type : ""
        }, that);
        that.fileSizeHuman = ko.computed(function () {
            return bytesToSize(that.fileSize());
        }, that);
        that.onClear = function (fileData) {
            if (confirm('Сигурни ли сте?')) {
                fileData.clear && fileData.clear();
            }
        };
        that.onInvalidFileDrop = function (failedFiles) {
            var fileNames = [];
            for (var i = 0; i < failedFiles.length; i++) {
                fileNames.push(failedFiles[i].name);
            }
            var message = 'Invalid file type: ' + fileNames.join(', ');
            alert(message)
            console.error(message);
        };
        that.firstBytes = ko.computed(function () {
            if (that.imageBinary()) {
                var buf = new Uint8Array(that.imageBinary());
                var bytes = [];
                for (var i = 0; i < Math.min(10, buf.length) ; ++i) {
                    bytes.push(buf[i]);
                }
                return '[' + bytes.join(', ') + ']';
            } else {
                return '';
            }
        }, that);
        return that;
    };
    self.beforeRemoveSlot = function (element, index, data) {
        if (data.imageObjectURL()) {
            windowURL.revokeObjectURL(data.imageObjectURL());
        }
        if (element.nodeType === 1) {
            $(element).fadeOut(function () { $(element).remove(); });
        }
    };
    self.afterAddSlot = function (element) {
        if (element.nodeType === 1) {
            $(element).hide().fadeIn();
        }
    }
    self.images = ko.observableArray([slotModel()]);
    self.addSlot = function () {
        self.images.push(slotModel());
    };
    self.removeSlot = function (data) {
        self.images.remove(data);
    };
    self.totalSize = ko.computed(
        function () {
            var total = 0;
            ko.utils.arrayForEach(self.images(), function (image) {
                total += image.fileSize();
            });
            return total;
        }
     );
    return self;
};

