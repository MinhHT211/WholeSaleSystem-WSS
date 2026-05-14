import { eGeoCoordinateFormat } from 'app/configs/map.config';
import { OlMapService } from 'app/layout/common/olmap/olmap.service';
import { CookieService } from 'ngx-cookie-service';

import { Pipe, PipeTransform } from '@angular/core';

export var LAT_PIPE = true;
export var LON_PIPE = false;

@Pipe({ name: 'geoCoordinate', pure: false, standalone: true })
export class GeoCoordinatePipe implements PipeTransform {
    constructor(
        private _cookieService: CookieService,
        private _olMapService: OlMapService
    ) {}

    transform(coordinate: number, type: boolean): any {
        var coordinateType =
            eGeoCoordinateFormat.DEGREES_MINUTES_SECONDS_WITH_HEMISPHERE;

        if (this._cookieService.check(this._olMapService.coordinateFormat)) {
            coordinateType = this._cookieService.get(
                this._olMapService.coordinateFormat
            ) as eGeoCoordinateFormat;
        }

        if (type == LAT_PIPE) {
            return this.convertLat(coordinate, coordinateType);
        }

        return this.convertLon(coordinate, coordinateType);
    }

    transformForReport(coordinate: number, type: boolean) {
        var coordinateType = eGeoCoordinateFormat.DEGREES_MINUTES_SECONDS;

        if (type == LAT_PIPE) {
            return this.convertLat(coordinate, coordinateType);
        }

        return this.convertLon(coordinate, coordinateType);
    }

    private convertLat(
        lat: number,
        coordinateType: eGeoCoordinateFormat
    ): string {
        switch (coordinateType) {
            case eGeoCoordinateFormat.DEGREES:
                return this.degreeLat(lat);
            case eGeoCoordinateFormat.DEGREES_MINUTES_SECONDS:
                return this.degreesMinutesSecondsLat(lat);
            case eGeoCoordinateFormat.DEGREES_WITH_HEMISPHERE:
                return this.degreesWithHemisphereLat(lat);
            case eGeoCoordinateFormat.DEGREES_MINUTES:
                return this.degreesMinutesLat(lat);
            case eGeoCoordinateFormat.DEGREES_MINUTES_WITH_HEMISPHERE:
                return this.degreesMinutesWithHemisphereLat(lat);
            case eGeoCoordinateFormat.DEGREES_MINUTES_SECONDS_WITH_HEMISPHERE:
                return this.degreesMinutesSecondsWithHemisphereLat(lat);
        }
    }

    private convertLon(
        lon: number,
        coordinateType: eGeoCoordinateFormat
    ): string {
        switch (coordinateType) {
            case eGeoCoordinateFormat.DEGREES:
                return this.degreeLon(lon);
            case eGeoCoordinateFormat.DEGREES_MINUTES_SECONDS:
                return this.degreesMinutesSecondsLon(lon);
            case eGeoCoordinateFormat.DEGREES_WITH_HEMISPHERE:
                return this.degreesWithHemisphereLon(lon);
            case eGeoCoordinateFormat.DEGREES_MINUTES:
                return this.degreesMinutesLon(lon);
            case eGeoCoordinateFormat.DEGREES_MINUTES_WITH_HEMISPHERE:
                return this.degreesMinutesWithHemisphereLon(lon);
            case eGeoCoordinateFormat.DEGREES_MINUTES_SECONDS_WITH_HEMISPHERE:
                return this.degreesMinutesSecondsWithHemisphereLon(lon);
        }
    }

    private degreeLat(lat: number): string {
        return String(Math.round(lat * 100000000) / 100000000);
    }

    private degreeLon(lon: number): string {
        return String(Math.round(lon * 100000000) / 100000000);
    }

    private degreesWithHemisphereLat(lat: number): string {
        var hemisphere = lat > 0 ? 'N' : 'S';

        var latString =
            Math.round(Math.abs(lat) * 100000000) / 100000000 +
            ' ' +
            hemisphere;
        return latString;
    }

    private degreesWithHemisphereLon(lon: number): string {
        var hemisphere = lon > 0 ? 'E' : 'W';

        var lonString =
            Math.round(Math.abs(lon) * 100000000) / 100000000 +
            ' ' +
            hemisphere;
        return lonString;
    }

    private degreesMinutesLat(lat: number): string {
        var latDeg = Math.floor(lat);
        var latMin =
            Math.round((Math.abs(lat) - Math.abs(latDeg)) * 60 * 1000000) /
            1000000;

        return latDeg + '° ' + latMin + "'";
    }

    private degreesMinutesLon(lon: number): string {
        var lngDeg = Math.floor(lon);
        var lngMin =
            Math.round((Math.abs(lon) - Math.abs(lngDeg)) * 60 * 1000000) /
            1000000;

        return lngDeg + '° ' + lngMin + "'";
    }

    private degreesMinutesWithHemisphereLat(lat: number): string {
        var convertLat = Math.abs(lat);
        var latDeg = Math.floor(convertLat);
        var latMin = Math.round((convertLat - latDeg) * 60 * 1000000) / 1000000;
        var latCardinal = lat > 0 ? 'N' : 'S';

        return latDeg + '° ' + latMin + "'" + ' ' + latCardinal;
    }

    private degreesMinutesWithHemisphereLon(lon: number): string {
        var convertLng = Math.abs(lon);
        var lngDeg = Math.floor(convertLng);
        var lngMin = Math.round((convertLng - lngDeg) * 60 * 1000000) / 1000000;
        var lngCardinal = lon > 0 ? 'E' : 'W';

        return lngDeg + '° ' + lngMin + "'" + ' ' + lngCardinal;
    }

    private degreesMinutesSecondsLat(lat: number): string {
        var latDeg = Math.floor(lat);
        var m =
            Math.round((Math.abs(lat) - Math.abs(latDeg)) * 60 * 1000000) /
            1000000;
        var latMin = Math.floor(m);
        var latSecond =
            Math.round((Math.abs(m) - Math.abs(latMin)) * 60 * 1000000) /
            1000000;

        return latDeg + '° ' + latMin + "' " + latSecond + "''";
    }

    private degreesMinutesSecondsLon(lon: number): string {
        var lonDeg = Math.floor(lon);
        var m =
            Math.round((Math.abs(lon) - Math.abs(lonDeg)) * 60 * 1000000) /
            1000000;
        var lonMin = Math.floor(m);
        var lonSecond =
            Math.round((Math.abs(m) - Math.abs(lonMin)) * 60 * 1000000) /
            1000000;

        return lonDeg + '° ' + lonMin + "' " + lonSecond + "''";
    }

    private degreesMinutesSecondsWithHemisphereLat(lat: number): string {
        var convertLat = Math.abs(lat);
        var latDeg = Math.floor(convertLat);
        var m = Math.round((convertLat - latDeg) * 60 * 1000000) / 1000000;
        var latMin = Math.floor(m);
        var latSecond = Math.round((m - latMin) * 60 * 1000000) / 1000000;
        var latCardinal = lat > 0 ? 'N' : 'S';

        return (
            latDeg + '° ' + latMin + "' " + latSecond + "''" + ' ' + latCardinal
        );
    }

    private degreesMinutesSecondsWithHemisphereLon(lon: number): string {
        var convertLon = Math.abs(lon);
        var lonDeg = Math.floor(convertLon);
        var m = Math.round((convertLon - lonDeg) * 60 * 1000000) / 1000000;
        var lonMin = Math.floor(m);
        var lonSecond = Math.round((m - lonMin) * 60 * 1000000) / 1000000;
        var lonCardinal = lon > 0 ? 'E' : 'W';

        return (
            lonDeg + '° ' + lonMin + "' " + lonSecond + "''" + ' ' + lonCardinal
        );
    }
}
