// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCCharacterShiningPacket : IMessage<GCCharacterShiningPacket>
    {
        private static readonly MessageParser<GCCharacterShiningPacket> _parser = new MessageParser<GCCharacterShiningPacket>(() => new GCCharacterShiningPacket());
        
        public static MessageParser<GCCharacterShiningPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCCharacterShiningPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> shinings_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Shinings { get { return shinings_; } }

        public GCCharacterShiningPacket Clone() { return new GCCharacterShiningPacket(this); }

        public GCCharacterShiningPacket(GCCharacterShiningPacket other) : this()
        {
            vid_ = other.vid_;
            shinings_.Add(other.shinings_);
        }

        public override bool Equals(object other) { return Equals(other as GCCharacterShiningPacket); }
        
        public bool Equals(GCCharacterShiningPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCCharacterShiningPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
