// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCCharacterDeletePacket : IMessage<GCCharacterDeletePacket>
    {
        private static readonly MessageParser<GCCharacterDeletePacket> _parser = new MessageParser<GCCharacterDeletePacket>(() => new GCCharacterDeletePacket());
        
        public static MessageParser<GCCharacterDeletePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCCharacterDeletePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public GCCharacterDeletePacket Clone() { return new GCCharacterDeletePacket(this); }

        public GCCharacterDeletePacket(GCCharacterDeletePacket other) : this()
        {
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as GCCharacterDeletePacket); }
        
        public bool Equals(GCCharacterDeletePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCCharacterDeletePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
