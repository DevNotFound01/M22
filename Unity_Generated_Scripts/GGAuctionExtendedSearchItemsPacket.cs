// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionExtendedSearchItemsPacket : IMessage<GGAuctionExtendedSearchItemsPacket>
    {
        private static readonly MessageParser<GGAuctionExtendedSearchItemsPacket> _parser = new MessageParser<GGAuctionExtendedSearchItemsPacket>(() => new GGAuctionExtendedSearchItemsPacket());
        
        public static MessageParser<GGAuctionExtendedSearchItemsPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionExtendedSearchItemsPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint page_;
        public uint Page
        {
            get { return page_; }
            set { page_ = value; }
        }

        private uint language_;
        public uint Language
        {
            get { return language_; }
            set { language_ = value; }
        }

        private TExtendedDataAuctionSearch options_;
        public TExtendedDataAuctionSearch Options
        {
            get { return options_; }
            set { options_ = value; }
        }

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        public GGAuctionExtendedSearchItemsPacket Clone() { return new GGAuctionExtendedSearchItemsPacket(this); }

        public GGAuctionExtendedSearchItemsPacket(GGAuctionExtendedSearchItemsPacket other) : this()
        {
            pid_ = other.pid_;
            page_ = other.page_;
            language_ = other.language_;
            options_ = other.options_;
            map_index_ = other.map_index_;
            channel_ = other.channel_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionExtendedSearchItemsPacket); }
        
        public bool Equals(GGAuctionExtendedSearchItemsPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionExtendedSearchItemsPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
