import Foundation
import CoreLocation

class LocationHelper: NSObject, CLLocationManagerDelegate {
    let manager = CLLocationManager()
    let semaphore = DispatchSemaphore(value: 0)
    var done = false

    func run() {
        manager.delegate = self
        manager.desiredAccuracy = kCLLocationAccuracyKilometer
        manager.requestWhenInUseAuthorization()
        manager.startUpdatingLocation()

        // En fazla 6 saniye bekle
        DispatchQueue.global().asyncAfter(deadline: .now() + 6) {
            if !self.done {
                self.done = true
                self.semaphore.signal()
            }
        }
        semaphore.wait()
    }

    func locationManager(_ manager: CLLocationManager, didUpdateLocations locations: [CLLocation]) {
        guard !done, let loc = locations.last else { return }
        done = true
        manager.stopUpdatingLocation()

        let geocoder = CLGeocoder()
        geocoder.reverseGeocodeLocation(loc) { placemarks, _ in
            let city = placemarks?.first?.administrativeArea
                ?? placemarks?.first?.locality
                ?? "Konum"
            print("\(city)|\(loc.coordinate.latitude)|\(loc.coordinate.longitude)")
            self.semaphore.signal()
        }
    }

    func locationManager(_ manager: CLLocationManager, didFailWithError error: Error) {
        if !done {
            done = true
            semaphore.signal()
        }
    }
}

let helper = LocationHelper()
helper.run()
