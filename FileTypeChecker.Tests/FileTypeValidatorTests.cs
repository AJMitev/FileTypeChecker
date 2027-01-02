using FileTypeChecker.Types;

namespace FileTypeChecker.Tests
{
    using System;
    using System.IO;
    using Exceptions;
    using Types;
    using NUnit.Framework;
    using System.Reflection;

    [TestFixture]
    public class FileTypeValidatorTests
    {
        private const string FilesPath = "./files/";

        [Test]
        public void IsTypeRecognizable_ShouldThrowArgumentNullExceptionIfStreamIsNull()
            => Assert.Catch<ArgumentNullException>(() => FileTypeValidator.IsTypeRecognizable(null as Stream));

        [Test]
        public void IsTypeRecognizable_ShouldThrowArgumentNullExceptionIfStreamIsEmpty()
            => Assert.Catch<ArgumentNullException>(() => FileTypeValidator.IsTypeRecognizable(Stream.Null));

        [Test]
        public void IsTypeRecognizable_ShouldReturnFalseIfFormatIsUnknown()
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, "test"));

            var expected = false;

            var actual = FileTypeValidator.IsTypeRecognizable(fileStream);

            Assert.AreEqual(expected, actual);
        }

        [Test]
        [TestCase(new byte[] { (byte)'[', (byte)']' })]
        [TestCase(new byte[] { 0x00 })]
        [TestCase(new byte[] { 0x00, 0x00, 0x00, 0x00 })]
        [TestCase(new byte[] { 0x00, 0x00, 0x00, 0x00, 0x66 })]
        public void ShortInputs_ShouldNotBeRecognizedAsFalsePositives(byte[] data)
        {
            Assert.IsFalse(FileTypeValidator.IsTypeRecognizable(data));
            Assert.IsFalse(FileTypeValidator.IsTypeRecognizable((ReadOnlySpan<byte>)data));
            Assert.Throws<TypeNotFoundException>(() => FileTypeValidator.GetFileType(data));
            Assert.IsFalse(FileTypeValidator.TryGetFileType((ReadOnlySpan<byte>)data).HasMatch);

            using var stream = new MemoryStream(data);
            Assert.IsFalse(FileTypeValidator.IsTypeRecognizable(stream));
            stream.Position = 0;
            Assert.Throws<TypeNotFoundException>(() => FileTypeValidator.GetFileType(stream));
            stream.Position = 0;
            Assert.IsFalse(FileTypeValidator.TryGetFileType(stream).HasMatch);
        }

        [Test]
        [TestCase("test.bmp")]
        [TestCase("test.jpg")]
        [TestCase("test.png")]
        [TestCase("test.gif")]
        [TestCase("test.tif")]
        [TestCase("test.psd")]
        [TestCase("test.pdf")]
        [TestCase("test.doc")]
        [TestCase("test.xml")]
        [TestCase("test.zip")]
        [TestCase("test.7z")]
        [TestCase("test.bz2")]
        [TestCase("test.gz")]
        [TestCase("test-bom.xml")]
        [TestCase("blob.mp3")]
        [TestCase("test.wmf")]
        [TestCase("test.ico")]
        [TestCase("365-doc.docx")]
        [TestCase("test.odt")]
        [TestCase("test.ods")]
        [TestCase("test.odp")]
        [TestCase("testwin10.zip")]
        [TestCase("test.webp")]
        [TestCase("sample.heic")]
        [TestCase("FileTypeCheckerLogo-150.heic")]
        [TestCase("test.mp4")]
        [TestCase("file_example_AVI_480_750kB.avi")]
        [TestCase("file_example_WAV_1MG.wav")]
        [TestCase("test.m4a")]
        [TestCase("test.flac")]
        [TestCase("test.ogg")]
        public void IsTypeRecognizable_ShouldReturnTrueIfFileIsRecognized(string filePath)
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, filePath));

            var expected = true;

            var actual = FileTypeValidator.IsTypeRecognizable(fileStream);

            Assert.AreEqual(expected, actual);
        }

        [Test]
        [TestCase("test.bmp", Bitmap.TypeMimeType)]
        [TestCase("test.jpg", JointPhotographicExpertsGroup.TypeMimeType)]
        [TestCase("test.png", PortableNetworkGraphic.TypeMimeType)]
        [TestCase("test.gif", GraphicsInterchangeFormat87.TypeMimeType)]
        [TestCase("test.tif", TaggedImageFileFormat.TypeMimeType)]
        [TestCase("test.psd", PhotoshopDocumentFile.TypeMimeType)]
        [TestCase("test.pdf", PortableDocumentFormat.TypeMimeType)]
        [TestCase("test.doc", MicrosoftOfficeDocument.TypeMimeType)]
        [TestCase("test.xml", ExtensibleMarkupLanguage.TypeMimeType)]
        [TestCase("test.zip", ZipFile.TypeMimeType)]
        [TestCase("test.7z", SevenZipFile.TypeMimeType)]
        [TestCase("test.bz2", BZip2File.TypeMimeType)]
        [TestCase("test.gz", Gzip.TypeMimeType)]
        [TestCase("blob.mp3", Mp3.TypeMimeType)]
        [TestCase("test.wmf", WindowsMetaFileType.TypeMimeType)]
        [TestCase("test.ico", Icon.TypeMimeType)]
        [TestCase("365-doc.docx", MicrosoftOffice365Document.TypeMimeType)]
        [TestCase("test.odt", OpenDocumentText.TypeMimeType)]
        [TestCase("test.ods", OpenDocumentSpreadsheet.TypeMimeType)]
        [TestCase("test.odp", OpenDocumentPresentation.TypeMimeType)]
        [TestCase("testwin10.zip", ZipFile.TypeMimeType)]
        [TestCase("test.webp", Webp.TypeMimeType)]
        [TestCase("sample.heic", HighEfficiencyImageFile.TypeMimeType)]
        [TestCase("FileTypeCheckerLogo-150.heic", HighEfficiencyImageFile.TypeMimeType)]
        [TestCase("file_example_AVI_480_750kB.avi", AudioVideoInterleaveVideoFormat.TypeMimeType)]
        [TestCase("file_example_WAV_1MG.wav", WaveformAudioFileFormat.TypeMimeType)]
        [TestCase("test.m4a", M4a.TypeMimeType)]
        [TestCase("test.flac", Flac.TypeMimeType)]
        [TestCase("test.ogg", Ogg.TypeMimeType)]
        public void GetFileType_ShouldReturnFileMimeType(string filePath, string expectedFileExtension)
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, filePath));

            var actualFileTypeExtension = FileTypeValidator.GetFileType(fileStream).MimeType;

            Assert.AreEqual(expectedFileExtension, actualFileTypeExtension);
        }

        [Test]
        [TestCase("test.bmp", Bitmap.TypeMimeType)]
        [TestCase("test.jpg", JointPhotographicExpertsGroup.TypeMimeType)]
        [TestCase("test.png", PortableNetworkGraphic.TypeMimeType)]
        [TestCase("test.gif", GraphicsInterchangeFormat87.TypeMimeType)]
        [TestCase("test.tif", TaggedImageFileFormat.TypeMimeType)]
        [TestCase("test.psd", PhotoshopDocumentFile.TypeMimeType)]
        [TestCase("test.pdf", PortableDocumentFormat.TypeMimeType)]
        [TestCase("test.doc", MicrosoftOfficeDocument.TypeMimeType)]
        [TestCase("test.xml", ExtensibleMarkupLanguage.TypeMimeType)]
        [TestCase("test.zip", ZipFile.TypeMimeType)]
        [TestCase("test.7z", SevenZipFile.TypeMimeType)]
        [TestCase("test.bz2", BZip2File.TypeMimeType)]
        [TestCase("test.gz", Gzip.TypeMimeType)]
        [TestCase("blob.mp3", Mp3.TypeMimeType)]
        [TestCase("test.wmf", WindowsMetaFileType.TypeMimeType)]
        [TestCase("test.ico", Icon.TypeMimeType)]
        [TestCase("365-doc.docx", MicrosoftOffice365Document.TypeMimeType)]
        [TestCase("test.odt", OpenDocumentText.TypeMimeType)]
        [TestCase("test.ods", OpenDocumentSpreadsheet.TypeMimeType)]
        [TestCase("test.odp", OpenDocumentPresentation.TypeMimeType)]
        [TestCase("testwin10.zip", ZipFile.TypeMimeType)]
        [TestCase("test.webp", Webp.TypeMimeType)]
        [TestCase("sample.heic", HighEfficiencyImageFile.TypeMimeType)]
        [TestCase("FileTypeCheckerLogo-150.heic", HighEfficiencyImageFile.TypeMimeType)]
        [TestCase("file_example_AVI_480_750kB.avi", AudioVideoInterleaveVideoFormat.TypeMimeType)]
        [TestCase("file_example_WAV_1MG.wav", WaveformAudioFileFormat.TypeMimeType)]
        [TestCase("test.m4a", M4a.TypeMimeType)]
        [TestCase("test.flac", Flac.TypeMimeType)]
        [TestCase("test.ogg", Ogg.TypeMimeType)]
        public void TryGetFileType_ShouldReturnFileMimeType(string filePath, string expectedFileExtension)
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, filePath));
            var match = FileTypeValidator.TryGetFileType(fileStream);

            Assert.AreEqual(expectedFileExtension, match.Type?.MimeType);
        }

        [Test]
        [TestCase("test.bmp", Bitmap.TypeExtension)]
        [TestCase("test.jpg", JointPhotographicExpertsGroup.TypeExtension)]
        [TestCase("test.png", PortableNetworkGraphic.TypeExtension)]
        [TestCase("test.gif", GraphicsInterchangeFormat87.TypeExtension)]
        [TestCase("test.tif", TaggedImageFileFormat.TypeExtension)]
        [TestCase("test.psd", PhotoshopDocumentFile.TypeExtension)]
        [TestCase("test.pdf", PortableDocumentFormat.TypeExtension)]
        [TestCase("test.doc", MicrosoftOfficeDocument.TypeExtension)]
        [TestCase("test.xml", ExtensibleMarkupLanguage.TypeExtension)]
        [TestCase("test.zip", ZipFile.TypeExtension)]
        [TestCase("test.7z", SevenZipFile.TypeExtension)]
        [TestCase("test.bz2", BZip2File.TypeExtension)]
        [TestCase("test.gz", Gzip.TypeExtension)]
        [TestCase("blob.mp3", Mp3.TypeExtension)]
        [TestCase("test.wmf", WindowsMetaFileType.TypeExtension)]
        [TestCase("test.ico", Icon.TypeExtension)]
        [TestCase("365-doc.docx", MicrosoftOffice365Document.TypeExtension)]
        [TestCase("test.odt", OpenDocumentText.TypeExtension)]
        [TestCase("test.ods", OpenDocumentSpreadsheet.TypeExtension)]
        [TestCase("test.odp", OpenDocumentPresentation.TypeExtension)]
        [TestCase("testwin10.zip", ZipFile.TypeExtension)]
        [TestCase("test.webp", Webp.TypeExtension)]
        [TestCase("sample.heic", HighEfficiencyImageFile.TypeExtension)]
        [TestCase("FileTypeCheckerLogo-150.heic", HighEfficiencyImageFile.TypeExtension)]
        [TestCase("file_example_AVI_480_750kB.avi", AudioVideoInterleaveVideoFormat.TypeExtension)]
        [TestCase("file_example_WAV_1MG.wav", WaveformAudioFileFormat.TypeExtension)]
        [TestCase("test.m4a", M4a.TypeExtension)]
        [TestCase("test.flac", Flac.TypeExtension)]
        [TestCase("test.ogg", Ogg.TypeExtension)]
        public void GetFileType_ShouldReturnFileExtension(string filePath, string expectedFileExtension)
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, filePath));

            var actualFileTypeExtension = FileTypeValidator.GetFileType(fileStream).Extension;

            Assert.AreEqual(expectedFileExtension, actualFileTypeExtension);
        }

        [Test]
        [TestCase("test.bmp", Bitmap.TypeExtension)]
        [TestCase("test.jpg", JointPhotographicExpertsGroup.TypeExtension)]
        [TestCase("test.png", PortableNetworkGraphic.TypeExtension)]
        [TestCase("test.gif", GraphicsInterchangeFormat87.TypeExtension)]
        [TestCase("test.tif", TaggedImageFileFormat.TypeExtension)]
        [TestCase("test.psd", PhotoshopDocumentFile.TypeExtension)]
        [TestCase("test.pdf", PortableDocumentFormat.TypeExtension)]
        [TestCase("test.doc", MicrosoftOfficeDocument.TypeExtension)]
        [TestCase("test.xml", ExtensibleMarkupLanguage.TypeExtension)]
        [TestCase("test.zip", ZipFile.TypeExtension)]
        [TestCase("test.7z", SevenZipFile.TypeExtension)]
        [TestCase("test.bz2", BZip2File.TypeExtension)]
        [TestCase("test.gz", Gzip.TypeExtension)]
        [TestCase("blob.mp3", Mp3.TypeExtension)]
        [TestCase("test.wmf", WindowsMetaFileType.TypeExtension)]
        [TestCase("test.ico", Icon.TypeExtension)]
        [TestCase("365-doc.docx", MicrosoftOffice365Document.TypeExtension)]
        [TestCase("test.odt", OpenDocumentText.TypeExtension)]
        [TestCase("test.ods", OpenDocumentSpreadsheet.TypeExtension)]
        [TestCase("test.odp", OpenDocumentPresentation.TypeExtension)]
        [TestCase("testwin10.zip", ZipFile.TypeExtension)]
        [TestCase("test.webp", Webp.TypeExtension)]
        [TestCase("sample.heic", HighEfficiencyImageFile.TypeExtension)]
        [TestCase("FileTypeCheckerLogo-150.heic", HighEfficiencyImageFile.TypeExtension)]
        [TestCase("test-offset.mp4", M4V.TypeExtension)]
        [TestCase("file_example_AVI_480_750kB.avi", AudioVideoInterleaveVideoFormat.TypeExtension)]
        [TestCase("file_example_WAV_1MG.wav", WaveformAudioFileFormat.TypeExtension)]
        [TestCase("test.m4a", M4a.TypeExtension)]
        [TestCase("test.flac", Flac.TypeExtension)]
        [TestCase("test.ogg", Ogg.TypeExtension)]
        public void TryGetFileType_ShouldReturnFileExtension(string filePath, string expectedFileExtension)
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, filePath));
            var match = FileTypeValidator.TryGetFileType(fileStream);

            Assert.AreEqual(expectedFileExtension, match.Type?.Extension);
        }

        [Test]
        [TestCase("test.png")]
        [TestCase("test.webp")]
        [TestCase("test.mp4")]
        public void TryGetFileType_MatchShouldReturnTrueWhenTypeIsValid(string fileName)
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, fileName));
            var match = FileTypeValidator.TryGetFileType(fileStream);

            Assert.IsTrue(match.HasMatch);
        }

        [Test]
        public void TryGetFileType_MatchShouldReturnFalseWhenStreamIsNull()
        {
            var match = FileTypeValidator.TryGetFileType((Stream)null);

            Assert.IsFalse(match.HasMatch);
        }

        [Test]
        public void TryGetFileType_TypeShouldNotBeNull()
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, "test.png"));
            var match = FileTypeValidator.TryGetFileType(fileStream);

            Assert.IsNotNull(match.Type);
        }


        [Test]
        public void TryGetFileType_TypeShouldBeCorrectType()
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, "test.png"));
            var match = FileTypeValidator.TryGetFileType(fileStream);
            var expectedType = new PortableNetworkGraphic();

            Assert.AreEqual(match.Type.Name, expectedType.Name);
        }

        [Test]
        public void TryGetFileType_TypeShouldBeNullWhenNotMatching()
        {
            var match = FileTypeValidator.TryGetFileType((Stream)null);

            Assert.IsNull(match.Type);
        }

        [Test]
        [TestCase("test.bmp", Bitmap.TypeName)]
        [TestCase("test.jpg", JointPhotographicExpertsGroup.TypeName)]
        [TestCase("test.png", PortableNetworkGraphic.TypeName)]
        [TestCase("test.gif", GraphicsInterchangeFormat89.TypeName)]
        [TestCase("test.tif", TaggedImageFileFormat.TypeName)]
        [TestCase("test.psd", PhotoshopDocumentFile.TypeName)]
        [TestCase("test.pdf", PortableDocumentFormat.TypeName)]
        [TestCase("test.doc", MicrosoftOfficeDocument.TypeName)]
        [TestCase("test.xml", ExtensibleMarkupLanguage.TypeName)]
        [TestCase("test.zip", ZipFile.TypeName)]
        [TestCase("test.7z", SevenZipFile.TypeName)]
        [TestCase("test.bz2", BZip2File.TypeName)]
        [TestCase("test.gz", Gzip.TypeName)]
        [TestCase("blob.mp3", Mp3.TypeName)]
        [TestCase("test.wmf", WindowsMetaFileType.TypeName)]
        [TestCase("test.ico", Icon.TypeName)]
        [TestCase("365-doc.docx", MicrosoftOffice365Document.TypeName)]
        [TestCase("test.odt", OpenDocumentText.TypeName)]
        [TestCase("test.ods", OpenDocumentSpreadsheet.TypeName)]
        [TestCase("test.odp", OpenDocumentPresentation.TypeName)]
        [TestCase("testwin10.zip", ZipFile.TypeName)]
        [TestCase("test.webp", Webp.TypeName)]
        [TestCase("sample.heic", HighEfficiencyImageFile.TypeName)]
        [TestCase("FileTypeCheckerLogo-150.heic", HighEfficiencyImageFile.TypeName)]
        [TestCase("file_example_AVI_480_750kB.avi", AudioVideoInterleaveVideoFormat.TypeName)]
        [TestCase("file_example_WAV_1MG.wav", WaveformAudioFileFormat.TypeName)]
        [TestCase("test.m4a", M4a.TypeName)]
        [TestCase("test.flac", Flac.TypeName)]
        [TestCase("test.ogg", Ogg.TypeName)]
        public void GetFileType_ShouldReturnFileName(string filePath, string expectedFileTypeName)
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, filePath));
            var actualFileTypeName = FileTypeValidator.GetFileType(fileStream).Name;

            Assert.AreEqual(expectedFileTypeName, actualFileTypeName);
        }

        [Test]
        public void GetFileType_ShouldThrowTypeNotFoundExceptionWhenTypeIsNotRegistered()
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, "test"));
            Assert.Throws<TypeNotFoundException>(() => FileTypeValidator.GetFileType(fileStream));
        }

        [Test]
        public void GetFileType_ShouldThrowArgumentNullExceptionIfStreamIsNull()
            => Assert.Catch<ArgumentNullException>(() => FileTypeValidator.GetFileType(fileContent: (Stream)null));

        [Test]
        public void Is_ShouldThrowExceptionIfStreamIsNull()
            => Assert.Catch<ArgumentNullException>(() => FileTypeValidator.Is<Bitmap>(Stream.Null));

        [Test]
        public void Is_ShouldReturnTrueIfTheTypesMatch()
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, "test.bmp"));
            var actual = FileTypeValidator.Is<Bitmap>(fileStream);

            Assert.IsTrue(actual);
        }

        [Test]
        public void Is_ShouldReturnFalseIfTypesDidNotMatch()
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, "test.bmp"));
            var actual = FileTypeValidator.Is<Gzip>(fileStream);

            Assert.IsFalse(actual);
        }

        [Test]
        public void Is_ShouldDistinguishOpenDocumentTypesOnSmallBuffers()
        {
            // GetFileBytes reads only 24 bytes; within that window the three OpenDocument
            // formats share an identical prefix and are told apart solely by the stored
            // mimetype size field. This pins that discriminator so it cannot regress silently.
            var odt = GetFileBytes("test.odt");
            var ods = GetFileBytes("test.ods");
            var odp = GetFileBytes("test.odp");

            Assert.Multiple(() =>
            {
                Assert.IsTrue(FileTypeValidator.Is<OpenDocumentText>(odt));
                Assert.IsTrue(FileTypeValidator.Is<OpenDocumentSpreadsheet>(ods));
                Assert.IsTrue(FileTypeValidator.Is<OpenDocumentPresentation>(odp));

                // Not a sibling OpenDocument type, despite the shared prefix.
                Assert.IsFalse(FileTypeValidator.Is<OpenDocumentSpreadsheet>(odt));
                Assert.IsFalse(FileTypeValidator.Is<OpenDocumentPresentation>(odt));
                Assert.IsFalse(FileTypeValidator.Is<OpenDocumentText>(ods));
                Assert.IsFalse(FileTypeValidator.Is<OpenDocumentText>(odp));

                // Not a generic ZIP or an OOXML (docx) container, and vice versa.
                Assert.IsFalse(FileTypeValidator.Is<ZipFile>(odt));
                Assert.IsFalse(FileTypeValidator.Is<MicrosoftOffice365Document>(odt));
                Assert.IsFalse(FileTypeValidator.Is<OpenDocumentText>(GetFileBytes("365-doc.docx")));
                Assert.IsFalse(FileTypeValidator.Is<OpenDocumentText>(GetFileBytes("test.zip")));
            });
        }

        [Test]
        [TestCase("test.bmp", typeof(Bitmap))]
        [TestCase("test.jpg", typeof(JointPhotographicExpertsGroup))]
        [TestCase("test.png", typeof(PortableNetworkGraphic))]
        [TestCase("test.gif", typeof(GraphicsInterchangeFormat89))]
        [TestCase("test.tif", typeof(TaggedImageFileFormat))]
        [TestCase("test.psd", typeof(PhotoshopDocumentFile))]
        [TestCase("test.pdf", typeof(PortableDocumentFormat))]
        [TestCase("test.doc", typeof(MicrosoftOfficeDocument))]
        [TestCase("test.xml", typeof(ExtensibleMarkupLanguage))]
        [TestCase("test.zip", typeof(ZipFile))]
        [TestCase("test.7z", typeof(SevenZipFile))]
        [TestCase("test.bz2", typeof(BZip2File))]
        [TestCase("test.gz", typeof(Gzip))]
        [TestCase("blob.mp3", typeof(MpegAudio))]
        [TestCase("test.wmf", typeof(WindowsMetaFileType))]
        [TestCase("test.ico", typeof(Icon))]
        [TestCase("365-doc.docx", typeof(MicrosoftOffice365Document))]
        [TestCase("test.odt", typeof(OpenDocumentText))]
        [TestCase("test.ods", typeof(OpenDocumentSpreadsheet))]
        [TestCase("test.odp", typeof(OpenDocumentPresentation))]
        [TestCase("365-doc-empty.docx", typeof(MicrosoftOffice365Document))]
        [TestCase("testwin10.zip", typeof(ZipFile))]
        [TestCase("test.webp", typeof(Webp))]
        [TestCase("sample.heic", typeof(HighEfficiencyImageFile))]
        [TestCase("FileTypeCheckerLogo-150.heic", typeof(HighEfficiencyImageFile))]
        [TestCase("issue311docx.testfile", typeof(MicrosoftOffice365Document))]
        [TestCase("test-issue-41.xlsx", typeof(MicrosoftOffice365Document))]
        [TestCase("test-issue-59.xlsx", typeof(MicrosoftOffice365Document))]
        [TestCase("file_example_AVI_480_750kB.avi", typeof(AudioVideoInterleaveVideoFormat))]
        [TestCase("file_example_WAV_1MG.wav", typeof(WaveformAudioFileFormat))]
        [TestCase("test.m4a", typeof(M4a))]
        [TestCase("test.flac", typeof(Flac))]
        [TestCase("test.ogg", typeof(Ogg))]
        public void GetFileType_ShouldReturnAccurateTypeWhenUsingBytes(string fileName, Type expectedType)
        {
            var buffer = GetFileBytes(fileName);
            var type = FileTypeValidator.GetFileType(buffer).GetType();

            Assert.AreEqual(expectedType, type);
        }

        [Test]
        [TestCase("arbitrary_csv_1.txt", typeof(ArbitraryCsv1FileType))]
        [TestCase("arbitrary_csv_2.txt", typeof(ArbitraryCsv2FileType))]
        public void GetFileType_ShouldUseTheMinimalBufferSizeWhenUsingStream(string fileName, Type expectedType)
        {
            using var stream = File.OpenRead(Path.Combine(FilesPath, fileName));
            var type = FileTypeValidator.GetFileType(stream).GetType();
            Assert.AreEqual(expectedType, type);
        }

        private static byte[] GetFileBytes(string fileName)
        {
            using var fileStream = File.OpenRead(Path.Combine(FilesPath, fileName));
            var buffer = new byte[24];
            fileStream.Position = 0;
            fileStream.ReadExactly(buffer);
            return buffer;
        }

    }
}