// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCFishingFishInfoPacket : IMessage<GCFishingFishInfoPacket>
    {
        private static readonly MessageParser<GCFishingFishInfoPacket> _parser = new MessageParser<GCFishingFishInfoPacket>(() => new GCFishingFishInfoPacket());
        
        public static MessageParser<GCFishingFishInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCFishingFishInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint info_;
        public uint Info
        {
            get { return info_; }
            set { info_ = value; }
        }

        public GCFishingFishInfoPacket Clone() { return new GCFishingFishInfoPacket(this); }

        public GCFishingFishInfoPacket(GCFishingFishInfoPacket other) : this()
        {
            info_ = other.info_;
        }

        public override bool Equals(object other) { return Equals(other as GCFishingFishInfoPacket); }
        
        public bool Equals(GCFishingFishInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCFishingFishInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
