// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPlayerLanguageInformationPacket : IMessage<CGPlayerLanguageInformationPacket>
    {
        private static readonly MessageParser<CGPlayerLanguageInformationPacket> _parser = new MessageParser<CGPlayerLanguageInformationPacket>(() => new CGPlayerLanguageInformationPacket());
        
        public static MessageParser<CGPlayerLanguageInformationPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPlayerLanguageInformationPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString player_name_;
        public Google.Protobuf.ByteString PlayerName
        {
            get { return player_name_; }
            set { player_name_ = value; }
        }

        public CGPlayerLanguageInformationPacket Clone() { return new CGPlayerLanguageInformationPacket(this); }

        public CGPlayerLanguageInformationPacket(CGPlayerLanguageInformationPacket other) : this()
        {
            player_name_ = other.player_name_;
        }

        public override bool Equals(object other) { return Equals(other as CGPlayerLanguageInformationPacket); }
        
        public bool Equals(CGPlayerLanguageInformationPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPlayerLanguageInformationPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
