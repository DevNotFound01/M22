// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPlayerOnlineInformationPacket : IMessage<GCPlayerOnlineInformationPacket>
    {
        private static readonly MessageParser<GCPlayerOnlineInformationPacket> _parser = new MessageParser<GCPlayerOnlineInformationPacket>(() => new GCPlayerOnlineInformationPacket());
        
        public static MessageParser<GCPlayerOnlineInformationPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPlayerOnlineInformationPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString player_name_;
        public Google.Protobuf.ByteString PlayerName
        {
            get { return player_name_; }
            set { player_name_ = value; }
        }

        private int language_id_;
        public int LanguageId
        {
            get { return language_id_; }
            set { language_id_ = value; }
        }

        public GCPlayerOnlineInformationPacket Clone() { return new GCPlayerOnlineInformationPacket(this); }

        public GCPlayerOnlineInformationPacket(GCPlayerOnlineInformationPacket other) : this()
        {
            player_name_ = other.player_name_;
            language_id_ = other.language_id_;
        }

        public override bool Equals(object other) { return Equals(other as GCPlayerOnlineInformationPacket); }
        
        public bool Equals(GCPlayerOnlineInformationPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPlayerOnlineInformationPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
