// go-qr's CLI for the cross-language benchmark: Standard QR encode and image decode through go-qr (piglig/go-qr), a Go library
// whose decoder reads photographs. Its public API decodes only images, and it reads and writes neither Micro QR nor rMQR, so
// decode-matrix and the other symbologies report unsupported.
//
//   - encode: qr.Encode with the level kept by WithoutECCBoost and the version fixed by WithVersionRange, as its encoding guide pins
//     both. Its default segmentation and mask choice stay, and it writes the UTF-8 bytes with no ECI.
//   - decode-image: qr.Decode over the grey pixels as an *image.Gray that shares the PGM's buffer, at default options.
package main

import (
	"errors"
	"image"
	"os"
	"strconv"

	qr "github.com/piglig/go-qr/v2"

	"xlang-go/protocol"
)

func main() {
	os.Exit(protocol.Run("go-qr", "github.com/piglig/go-qr/v2", load))
}

func load(args *protocol.Args) (*protocol.Operation, error) {
	if args.Symbology != "qr" {
		return nil, nil
	}
	switch args.Op {
	case "encode":
		text, err := protocol.ReadText(args.Input)
		if err != nil {
			return nil, err
		}
		levels := map[string]qr.ECC{"L": qr.ECCLow, "M": qr.ECCMedium, "Q": qr.ECCQuartile, "H": qr.ECCHigh}
		level, ok := levels[args.Ecc]
		version, err := strconv.Atoi(args.Version)
		if !ok || err != nil {
			return nil, errors.New("encode needs --ecc L, M, Q or H and --version 1 to 40")
		}
		encode := func() (*qr.Code, error) {
			return qr.Encode(text, qr.WithECC(level), qr.WithoutECCBoost(), qr.WithVersionRange(version, version))
		}
		return &protocol.Operation{
			Call: func() uint64 {
				code, err := encode()
				if err != nil {
					return 0
				}
				// The matrix size and its centre module, so the fold depends on the content.
				centre := uint64(0)
				if code.Module(code.Size()/2, code.Size()/2) {
					centre = 1
				}
				return uint64(code.Size())*2 + centre
			},
			Describe: func() string {
				code, err := encode()
				if err != nil {
					return protocol.Failed
				}
				return protocol.Matrix(code.Size(), code.Size(), func(row, col int) bool { return code.Module(col, row) })
			},
		}, nil
	case "decode-image":
		pgm, err := protocol.ReadPgm(args.Input)
		if err != nil {
			return nil, err
		}
		img := &image.Gray{Pix: pgm.Pixels, Stride: pgm.Width, Rect: image.Rect(0, 0, pgm.Width, pgm.Height)}
		decode := func() (string, bool) {
			result, err := qr.Decode(img)
			if err != nil {
				return "", false
			}
			return result.Text, true
		}
		return &protocol.Operation{
			Call: func() uint64 {
				text, ok := decode()
				if !ok {
					return 0
				}
				return protocol.FoldText(text)
			},
			Describe: func() string {
				text, ok := decode()
				if !ok {
					return protocol.Failed
				}
				return protocol.Decoded(text)
			},
		}, nil
	}
	return nil, nil
}
