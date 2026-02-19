var sofia = new google.maps.LatLng(42.696552, 23.32601);

// This is the minimum zoom level that we'll allow
var minZoomLevel = 11;

const defaultZoomLevel = 12;

// Bounds for Current Location
var strictBounds = new google.maps.LatLngBounds(
  new google.maps.LatLng(42.4, 23.0),
  new google.maps.LatLng(42.9, 23.7)
);


function boundsControl() {
    if (strictBounds.contains(map.getCenter())) return;

    // We're out of bounds - Move the map back within the bounds

    var c = map.getCenter(),
        x = c.lng(),
        y = c.lat(),
        maxX = strictBounds.getNorthEast().lng(),
        maxY = strictBounds.getNorthEast().lat(),
        minX = strictBounds.getSouthWest().lng(),
        minY = strictBounds.getSouthWest().lat();

    if (x < minX) x = minX;
    if (x > maxX) x = maxX;
    if (y < minY) y = minY;
    if (y > maxY) y = maxY;

    map.setCenter(new google.maps.LatLng(y, x));
}