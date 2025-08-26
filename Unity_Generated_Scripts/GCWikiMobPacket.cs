// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCWikiMobPacket : IMessage<GCWikiMobPacket>
    {
        private static readonly MessageParser<GCWikiMobPacket> _parser = new MessageParser<GCWikiMobPacket>(() => new GCWikiMobPacket());
        
        public static MessageParser<GCWikiMobPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCWikiMobPacket() { OnConstruction(); }

        partial void OnConstruction();

        private ulong ret_id_;
        public ulong RetId
        {
            get { return ret_id_; }
            set { ret_id_ = value; }
        }

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> mobs_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Mobs { get { return mobs_; } }

        public GCWikiMobPacket Clone() { return new GCWikiMobPacket(this); }

        public GCWikiMobPacket(GCWikiMobPacket other) : this()
        {
            ret_id_ = other.ret_id_;
            vnum_ = other.vnum_;
            mobs_.Add(other.mobs_);
        }

        public override bool Equals(object other) { return Equals(other as GCWikiMobPacket); }
        
        public bool Equals(GCWikiMobPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCWikiMobPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
